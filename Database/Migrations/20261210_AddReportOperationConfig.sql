/* Optional row-operation configuration stored as JSON per source report. */
IF COL_LENGTH(N'dbo.ReportDefinitions', N'OperationConfigJson') IS NULL
    ALTER TABLE dbo.ReportDefinitions ADD OperationConfigJson NVARCHAR(MAX) NULL;
GO
