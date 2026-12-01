using BD.Standard.FOM.Program.Utils;
using Kingdee.BOS;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using System;
using System.ComponentModel;

namespace BD.Standard.QT.OrderServicePlugIn.Fxiaoke
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("纷享销客项目数据拉取")]
    /// <summary>
    /// 执行计划：拉取纷享销客最近 N 天内有修改的项目数据。
    /// 注册类名：BD.Standard.QT.OrderServicePlugIn.Fxiaoke.PullFxiaokeProjectScheduleTask,BD.Standard.QT.OrderServicePlugIn
    /// 配置读取自存储过程 QT_PluginConfig，参数 'Fxiaoke'。
    /// </summary>
    public class PullFxiaokeProjectScheduleTask : IScheduleService
    {
        private const string LogDirectory = @"C:\BdStandPlugin\Fxiaoke";

        public void Run(Context ctx, Schedule schedule)
        {
            Logger logger = new Logger(LogDirectory, DateTime.Now.ToString("yyyy-MM-dd") + ".txt");

            try
            {
                FxiaokeConfig config = FxiaokeConfig.Load(ctx);
                var since = DateTimeOffset.UtcNow.AddDays(-config.Days);

                string result = new FxiaokeClient(config).QueryAll(since);
                logger.WriteLog("返回结果：" + result);
                HandleResult(ctx, result);
            }
            catch (Exception ex)
            {
                logger.WriteLog("ERROR: " + ex.Message);
                throw; // 抛出异常，避免执行计划假成功
            }
        }

        /// <summary>业务处理入口：接收原始结果字符串（未解析），接金蝶单据时重写此方法。</summary>
        protected virtual void HandleResult(Context ctx, string result)
        {
        }
    }
}
