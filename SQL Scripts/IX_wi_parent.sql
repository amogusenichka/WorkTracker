USE [WorkTracker]
GO

/****** Об'єкт:  Index [IX_wi_parent]    Дата створення скрипту: 12.12.2026 19:43:31 ******/ 
CREATE NONCLUSTERED INDEX [IX_wi_parent] ON [dbo].[work_items]
(
	[parent_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

