USE [WorkTracker]
GO

/****** Об'єкт:  Index [IX_hist_item]    Дата створення скрипту: 12.12.2026 19:41:51 ******/ 
CREATE NONCLUSTERED INDEX [IX_hist_item] ON [dbo].[work_item_history]
(
	[work_item_id] ASC,
	[changed_at] ASC,
	[history_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

