USE [WorkTracker]
GO

/****** Об'єкт:  Index [IX_audit_project]    Дата створення скрипту: 12.12.2026 19:41:14 ******/ 
CREATE NONCLUSTERED INDEX [IX_audit_project] ON [dbo].[project_audit]
(
	[project_id] ASC,
	[created_at] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

