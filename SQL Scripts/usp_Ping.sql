USE [WorkTracker]
GO

/****** Об`єкт:  StoredProcedure [dbo].[usp_Ping]    Дата створення скрипту: 15.12.2026 15:04:11 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_Ping]
as
begin
set nocount on;
select 1 as ok;
end
GO


