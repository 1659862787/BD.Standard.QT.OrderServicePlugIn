using Newtonsoft.Json.Linq;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace BD.Standard.QT.OrderServicePlugIn.Fxiaoke
{
    /// <summary>
    /// 纷享销客开放平台客户端：取 accessToken → 分页查询对象数据。
    /// 鉴权方式为请求头 authorization(Bearer) + x-fs-ea + x-fs-userid。
    /// 不解析返回内容，直接把各页原始响应拼成字符串返回。
    /// </summary>
    public class FxiaokeClient
    {
        /// <summary>单页条数，接口上限 100</summary>
        private const int PageSize = 100;

        /// <summary>最多翻页数（100 × 1000 = 10 万条）</summary>
        private const int MaxPages = 1000;

        private const int TimeoutMs = 60000;

        private readonly FxiaokeConfig _config;
        private readonly object _tokenLock = new object();
        private string _token;
        private DateTime _tokenExpireUtc = DateTime.MinValue;

        static FxiaokeClient()
        {
            // 部分服务器的组策略会关闭旧协议，显式打开 TLS1.2
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }

        public FxiaokeClient(FxiaokeConfig config)
        {
            if (config == null) throw new ArgumentNullException("config");
            _config = config;
        }

        /// <summary>
        /// 按 last_modified_time &gt;= sinceUtc 分页查询，返回所有页的原始响应（按行拼接）。
        /// </summary>
        public string QueryAll(DateTimeOffset sinceUtc)
        {
            var result = new StringBuilder();

            for (int page = 0; page < MaxPages; page++)
            {
                string response = QueryPage(sinceUtc, page * PageSize);

                if (result.Length > 0) result.AppendLine();
                result.Append(response);

                // 不解析结构：本页返回条数不足一页，说明已取完
                if (CountRecords(response) < PageSize) break;
            }

            return result.ToString();
        }

        private string QueryPage(DateTimeOffset sinceUtc, int offset)
        {
            const string apiPath = "/cgi/crm/v2/data/query";
            string token = GetToken();
            string response = PostQuery(GetQueryBody(sinceUtc, offset), token);

            // 令牌失效时刷新一次再重试
            if (!IsOk(response) && IsTokenInvalid(response))
            {
                lock (_tokenLock)
                {
                    RefreshTokenLocked();
                }

                response = PostQuery(GetQueryBody(sinceUtc, offset), GetToken());
            }

            return response;
        }

        private string GetToken()
        {
            lock (_tokenLock)
            {
                if (string.IsNullOrEmpty(_token) || DateTime.UtcNow >= _tokenExpireUtc)
                    RefreshTokenLocked();
                return _token;
            }
        }

        private void RefreshTokenLocked()
        {
            string body = "{"
                + "\"appId\":\"" + _config.AppId + "\","
                + "\"appSecret\":\"" + _config.AppSecret + "\","
                + "\"permanentCode\":\"" + _config.PermanentCode + "\","
                + "\"grantType\":\"app_secret\""
                + "}";

            string response = Post("/oauth2.0/token", body, null);
            _token = ExtractString(response, "accessToken");
            if (string.IsNullOrEmpty(_token))
                throw new Exception("纷享销客取 accessToken 失败：" + response);

            int expiresIn = ExtractInt(response, "expiresIn", 7200);
            // 提前 5 分钟过期，避免边界时间拿到即将失效的 token
            _tokenExpireUtc = DateTime.UtcNow.AddSeconds(Math.Max(60, expiresIn - 300));
        }

        private string GetQueryBody(DateTimeOffset sinceUtc, int offset)
        {
            long sinceMs = sinceUtc.ToUnixTimeMilliseconds();

            return "{"
                + "\"returnTotalNum\":1,"
                + "\"includeNull\":false,"
                + "\"data\":{"
                + "\"find_explicit_total_num\":true,"
                + "\"dataObjectApiName\":\"" + _config.ObjectApiName + "\","
                + "\"search_query_info\":{"
                + "\"offset\":" + offset.ToString(CultureInfo.InvariantCulture) + ","
                + "\"limit\":" + PageSize.ToString(CultureInfo.InvariantCulture) + ","
                + "\"orders\":[{\"fieldName\":\"last_modified_time\",\"isAsc\":false}],"
                + "\"filters\":" + BuildFilters(sinceMs) + ","
                + "\"fieldProjection\":[\"" + _config.Fields.Replace(",", "\",\"") + "\"]"
                + "}}}";
        }

        /// <summary>
        /// 生成查询过滤条件。优先使用存储过程配置的 Filters（JSON 数组），
        /// 支持 {sinceMs} / {since} 占位符（按 Days 计算的毫秒时间戳）；
        /// 未配置时回退为默认条件：last_modified_time &gt;= since。
        /// </summary>
        private string BuildFilters(long sinceMs)
        {
            string filters = _config.Filters;
            if (string.IsNullOrWhiteSpace(filters))
            {
                return "[{\"field_name\":\"last_modified_time\",\"operator\":\"GTE\",\"field_values\":["
                       + sinceMs.ToString(CultureInfo.InvariantCulture) + "]}]";
            }

            string since = sinceMs.ToString(CultureInfo.InvariantCulture);
            filters = filters.Trim()
                .Replace("{sinceMs}", since)
                .Replace("{since}", since);

            // 提前校验配置，写错时给出明确提示，而不是等接口返回晦涩错误
            try
            {
                JArray.Parse(filters);
            }
            catch (Exception ex)
            {
                throw new Exception("纷享销客过滤条件 Filters 配置不是合法的 JSON 数组：" + filters, ex);
            }

            return filters;
        }

        private string PostQuery(string body, string token)
        {
            string[] headers =
            {
                "authorization", "Bearer " + token,
                "x-fs-ea", _config.Ea,
                "x-fs-userid", _config.EmployeeId
            };
            return Post("/cgi/crm/v2/data/query", body, headers);
        }

        /// <summary>headers 为偶数个键值对：name, value, name, value ...</summary>
        private string Post(string apiPath, string body, string[] headers)
        {
            string url = _config.BaseUrl.TrimEnd('/') + apiPath
                         + (apiPath.IndexOf('?') >= 0 ? "&" : "?")
                         + "thirdTraceId=" + Guid.NewGuid().ToString("N");

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.KeepAlive = true;
            request.Timeout = TimeoutMs;
            request.ReadWriteTimeout = TimeoutMs;
            request.ServicePoint.Expect100Continue = false;

            if (headers != null)
            {
                for (int i = 0; i + 1 < headers.Length; i += 2)
                {
                    request.Headers[headers[i]] = headers[i + 1];
                }
            }

            byte[] data = Encoding.UTF8.GetBytes(body);
            request.ContentLength = data.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                // 4xx/5xx 也把响应体读出来，方便定位问题
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8))
                    {
                        return reader.ReadToEnd();
                    }
                }
                throw new Exception("纷享销客请求异常：" + ex.Message, ex);
            }
        }

        private static bool IsOk(string response)
        {
            return response != null
                   && (response.IndexOf("\"errorCode\":0", StringComparison.Ordinal) >= 0
                       || response.IndexOf("\"errorCode\": 0", StringComparison.Ordinal) >= 0);
        }

        private static bool IsTokenInvalid(string response)
        {
            return response != null
                   && (response.IndexOf("\"errorCode\":10001", StringComparison.Ordinal) >= 0
                       || response.IndexOf("accessToken", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>不解析结构，只数本页记录条数（依赖返回字段里包含 create_time）</summary>
        private static int CountRecords(string response)
        {
            if (string.IsNullOrEmpty(response)) return 0;

            const string marker = "\"create_time\":";
            int count = 0;
            int index = response.IndexOf(marker, StringComparison.Ordinal);
            while (index >= 0)
            {
                count++;
                index = response.IndexOf(marker, index + marker.Length, StringComparison.Ordinal);
            }
            return count;
        }

        /// <summary>从 JSON 文本里取字符串字段，不做反序列化</summary>
        private static string ExtractString(string json, string key)
        {
            if (string.IsNullOrEmpty(json)) return null;

            string marker = "\"" + key + "\"";
            int keyIndex = json.IndexOf(marker, StringComparison.Ordinal);
            if (keyIndex < 0) return null;

            int colon = json.IndexOf(':', keyIndex + marker.Length);
            if (colon < 0) return null;

            int start = json.IndexOf('"', colon + 1);
            if (start < 0) return null;

            int end = json.IndexOf('"', start + 1);
            if (end < 0) return null;

            return json.Substring(start + 1, end - start - 1);
        }

        private static int ExtractInt(string json, string key, int defaultValue)
        {
            if (string.IsNullOrEmpty(json)) return defaultValue;

            string marker = "\"" + key + "\"";
            int keyIndex = json.IndexOf(marker, StringComparison.Ordinal);
            if (keyIndex < 0) return defaultValue;

            int colon = json.IndexOf(':', keyIndex + marker.Length);
            if (colon < 0) return defaultValue;

            int start = colon + 1;
            while (start < json.Length && (json[start] == ' ' || json[start] == '\t')) start++;

            int end = start;
            while (end < json.Length && char.IsDigit(json[end])) end++;

            int value;
            return int.TryParse(json.Substring(start, end - start), out value) ? value : defaultValue;
        }
    }
}
