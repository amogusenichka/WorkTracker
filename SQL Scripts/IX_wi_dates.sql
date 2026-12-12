USE [WorkTracker]
GO

/****** Объект:  Index [IX_wi_dates]    Дата создания скрипта: 12.12.2026 19:43:20 ******/ 
CREATE NONCLUSTERED INDEX [IX_wi_dates] ON [dbo].[work_items]
(
	[project_id] ASC,
	[planned_start] ASC,
	[planned_end] ASC
)
INCLUDE([employee_id],[status_id]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

