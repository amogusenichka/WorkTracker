USE [WorkTracker]
GO

/****** Об'єкт:  UserDefinedTableType [dbo].[IdList]    Дата створення скрипту: 12.12.2026 19:16:47 ******/ 
CREATE TYPE [dbo].[IdList] AS TABLE(
	[id] [int] NOT NULL,
	PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO

