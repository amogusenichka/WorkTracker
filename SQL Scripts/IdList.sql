USE [WorkTracker]
GO

/****** Объект:  UserDefinedTableType [dbo].[IdList]    Дата создания скрипта: 12.12.2026 19:16:47 ******/ 
CREATE TYPE [dbo].[IdList] AS TABLE(
	[id] [int] NOT NULL,
	PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO

