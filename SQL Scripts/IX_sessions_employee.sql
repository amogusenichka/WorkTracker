USE [WorkTracker]
GO

/****** Об'єкт:  Index [IX_sessions_employee]   Дата створення скрипту: 12.12.2026 19:35:51 ******/ 
CREATE NONCLUSTERED INDEX [IX_sessions_employee] ON [dbo].[sessions]
(
	[employee_id] ASC,
	[expires_at] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO


