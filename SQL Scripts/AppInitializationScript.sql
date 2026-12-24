USE [WorkTracker]
GO

/****** Об'єкт:  User [WorkTrackerService]    Дата створення скрипту: 21.12.2026 21:29:03 ******/ 
CREATE USER [WorkTrackerService] FOR LOGIN [WorkTracker] WITH DEFAULT_SCHEMA=[dbo]
GRANT EXECUTE ON TYPE::dbo.IdList TO WorkTrackerService;
GRANT EXECUTE ON TYPE::dbo.WorkItemSave TO WorkTrackerService;
GO


