USE [WorkTracker]
GO

/****** Об'єкт:  UserDefinedTableType [dbo].[WorkItemSave]    Дата створення скрипту: 23.12.2026 16:05:22 ******/ 
CREATE TYPE [dbo].[WorkItemSave] AS TABLE(
	[work_item_id] [int] NULL,
	[row_version] [binary](8) NULL,
	[parent_order] [int] NULL,
	[order_no] [int] NOT NULL,
	[name] [nvarchar](200) NOT NULL,
	[employee_login] [nvarchar](50) NULL,
	[planned_start] [date] NOT NULL,
	[planned_end] [date] NOT NULL,
	[status_id] [tinyint] NULL
)
GO


