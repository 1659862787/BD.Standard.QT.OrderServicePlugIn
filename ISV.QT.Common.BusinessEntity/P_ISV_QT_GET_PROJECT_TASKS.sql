/*======================================================================
  存储过程：P_ISV_QT_GET_PROJECT_TASKS
  用途：查询模板项目下的全部任务，返回结果集的列名即 ProjectSave
        所需 Tasks 数组中每个任务的 JSON 标识。

  调用：EXEC dbo.P_ISV_QT_GET_PROJECT_TASKS @FPROJECT = <模板项目ID>,
                                            @FLOCALEID = <语言ID>

  注意：
    1. UID / ParentTaskUID 为 GUID 字符串，不能返回数值。
    2. 列别名即 JSON 契约，修改别名需同步确认业务侧。
    3. 每个业务库都需要单独部署本过程。
======================================================================*/

IF OBJECT_ID(N'dbo.P_ISV_QT_GET_PROJECT_TASKS', N'P') IS NOT NULL
    DROP PROCEDURE dbo.P_ISV_QT_GET_PROJECT_TASKS;
GO

CREATE PROCEDURE dbo.P_ISV_QT_GET_PROJECT_TASKS
    @FPROJECT  BIGINT,
    @FLOCALEID INT = 2052
AS
BEGIN
    SET NOCOUNT ON;

    IF OBJECT_ID(N'tempdb..#Task') IS NOT NULL
        DROP TABLE #Task;

    ;WITH Src AS (
        SELECT
            t.FID,
            CASE WHEN ISNULL(t.FPARENTTASK, 0) <= 0 THEN 0 ELSE t.FPARENTTASK END AS FPARENTTASK,
            t.FTSKPLANNEDST,
            t.FTSKPLANNEDED,
            t.FTSKSTARTTIME,
            t.FTSKENDTIME,
            t.FTSKDURATION,
            t.FTSKLEADER,
            t.FISSTART,
            t.FISEND,
            ROW_NUMBER() OVER (
                PARTITION BY CASE WHEN ISNULL(t.FPARENTTASK, 0) <= 0 THEN 0 ELSE t.FPARENTTASK END
                ORDER BY CASE WHEN t.FOUTLINENUMBER IS NULL THEN 1 ELSE 0 END,
                         LEN(t.FOUTLINENUMBER),
                         t.FOUTLINENUMBER,
                         t.FID
            ) AS SiblingNo
        FROM dbo.T_PLM_PDM_BASE_T t
        WHERE t.FPROJECT = @FPROJECT
    ),
    Tree AS (
        -- 根任务
        SELECT
            s.FID, s.FPARENTTASK, s.SiblingNo,
            s.FTSKPLANNEDST, s.FTSKPLANNEDED, s.FTSKSTARTTIME, s.FTSKENDTIME,
            s.FTSKDURATION, s.FTSKLEADER, s.FISSTART, s.FISEND,
            CAST(s.SiblingNo AS NVARCHAR(4000)) AS OutlineNumber,
            1 AS OutlineLevel,
            CAST(RIGHT('000000' + CAST(s.SiblingNo AS VARCHAR(20)), 6) AS VARCHAR(4000)) AS PathKey
        FROM Src s
        WHERE s.FPARENTTASK = 0
           OR NOT EXISTS (SELECT 1 FROM Src p WHERE p.FID = s.FPARENTTASK)

        UNION ALL

        -- 子任务
        SELECT
            c.FID, c.FPARENTTASK, c.SiblingNo,
            c.FTSKPLANNEDST, c.FTSKPLANNEDED, c.FTSKSTARTTIME, c.FTSKENDTIME,
            c.FTSKDURATION, c.FTSKLEADER, c.FISSTART, c.FISEND,
            CAST(t.OutlineNumber + N'.' + CAST(c.SiblingNo AS NVARCHAR(20)) AS NVARCHAR(4000)),
            t.OutlineLevel + 1,
            CAST(t.PathKey + '.' + RIGHT('000000' + CAST(c.SiblingNo AS VARCHAR(20)), 6) AS VARCHAR(4000))
        FROM Src c
        INNER JOIN Tree t ON c.FPARENTTASK = t.FID
    ),
    Ordered AS (
        SELECT
            t.*,
            ROW_NUMBER() OVER (ORDER BY t.PathKey) AS Seq,
            CASE WHEN EXISTS (SELECT 1 FROM Src c WHERE c.FPARENTTASK = t.FID)
                 THEN 1 ELSE 0 END AS HasChildren
        FROM Tree t
    )
    SELECT * INTO #Task FROM Ordered;

    -- 为每条任务生成 GUID 字符串 UID
    ALTER TABLE #Task ADD UID VARCHAR(36) NULL, ParentUID VARCHAR(36) NULL;
    UPDATE #Task SET UID = UPPER(CONVERT(VARCHAR(36), NEWID()));

    -- 子任务指向父任务的 UID
    UPDATE t
       SET ParentUID = p.UID
      FROM #Task t
      INNER JOIN #Task p ON p.FID = t.FPARENTTASK
     WHERE t.FPARENTTASK <> 0;

    -- 根任务（含找不到父节点的任务）统一为 -1
    UPDATE #Task SET ParentUID = '-1' WHERE ParentUID IS NULL;

    SELECT
        t.UID                                           AS [UID],
        t.Seq                                           AS [ID],
        l.FNAME                                         AS [Name],
        0                                               AS [Type],
        b.FCREATEDATE                                   AS [CreateDate],
        t.OutlineNumber                                 AS [OutlineNumber],
        t.OutlineLevel                                  AS [OutlineLevel],
        t.FTSKPLANNEDST                                 AS [Start],
        t.FTSKPLANNEDED                                 AS [Finish],
        t.FTSKSTARTTIME                                 AS [ActualStart],
        t.FTSKENDTIME                                   AS [ActualFinish],
        CAST(t.FTSKDURATION AS DECIMAL(18,2))           AS [Duration],
        21                                              AS [DurationFormat],
        CAST(0 AS DECIMAL(18,2))                        AS [ActualDuration],
        CASE WHEN t.FISEND = 1 THEN 100
             WHEN t.FISSTART = 1 THEN 50
             ELSE 0 END                                 AS [PercentComplete],
        4                                               AS [ConstraintType],
        t.FTSKPLANNEDST                                 AS [ConstraintDate],
        t.HasChildren                                   AS [Summary],
        0                                               AS [Milestone],
        0                                               AS [Critical],
        N''                                             AS [Notes],
        t.FTSKLEADER                                         AS [Principal],
        t.FTSKLEADER                                         AS [UserName],
        t.ParentUID                                     AS [ParentTaskUID],
        0                                               AS [Weight],
        CAST(CAST(t.FTSKDURATION AS DECIMAL(18,2)) AS VARCHAR(20)) AS [Work],
        CAST(1 AS BIT)                                  AS [AUTHTSKPROPVIEW],
        CAST(1 AS BIT)                                  AS [AUTHTSKPROPEDIT],
        CAST(N'Task' AS NVARCHAR(50))                   AS [Category],
        CAST(N'add' AS NVARCHAR(20))                    AS [__status],
        CONVERT(VARCHAR(30), t.Seq)                     AS [__orderTime],
        CAST(NULL AS BIT)                               AS [IsSubproject],
        1                                               AS [Estimated]
    FROM #Task t
    INNER JOIN dbo.T_PLM_PDM_BASE   b ON b.FID = t.FID
    LEFT  JOIN dbo.T_PLM_PDM_BASE_L l ON l.FID = t.FID AND l.FLOCALEID = @FLOCALEID
    ORDER BY t.Seq;

    DROP TABLE #Task;
END
GO
