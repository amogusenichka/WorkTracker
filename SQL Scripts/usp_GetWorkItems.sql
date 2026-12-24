USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_GetWorkItems]    Дата створення скрипту: 23.12.2026 16:01:38 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create   procedure [dbo].[usp_GetWorkItems] @token varbinary(32), @project_id int
as
begin
set nocount on;
declare @sid bigint, @emp int, @level tinyint;
exec dbo.usp_ValidateSession @token, 1, @sid output, @emp output
exec dbo.usp_RequireProjectAccess @emp, @project_id, 1, @level output;

select work_item_id, parent_id, parent_order, order_no, name, employee_login, planned_start, planned_end, actual_start, actual_end, status_id, row_version
from dbo.fn_WorkItems(@project_id)
order by isnull(parent_order, order_no), case when parent_order is null then 0 else order_no end;
end
GO


