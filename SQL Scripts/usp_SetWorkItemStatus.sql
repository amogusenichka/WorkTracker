USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_SetWorkItemStatus]    Дата створення скрипту: 12.12.2026 19:14:13 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_SetWorkItemStatus]
@token varbinary(32),
@work_item_id int,
@new_status_id tinyint,
@row_version binary(8)
as
begin
set nocount on;
set xact_abort on;
declare @sid bigint, @emp int, @old tinyint, @project int, @owner int, @level tinyint;
exec dbo.usp_ValidateSession @token, 2, @sid output, @emp output

select @old = status_id, @project = project_id, @owner = employee_id
from dbo.work_items where work_item_id = @work_item_id;
if @project is null throw 50004, N'Work item not found.', 1;
if @old is null throw 50009, N'Status of a task is calculated from its subtasks.', 1;

exec dbo.usp_RequireProjectAccess @emp, @project, 2, @level output;
if @level = 2 and ISNULL(@owner, 0) <> @emp
throw 50008, N'RU may change only own work items.', 1;

declare @today date = cast(sysdatetime() as date);

begin tran;
update dbo.work_items
set status_id = @new_status_id,
actual_start = case when @new_status_id = 1 then null
when actual_start is null then @today
else actual_start end,
actual_end = case when @new_status_id = 3 then @today else null end
where work_item_id = @work_item_id and row_version = @row_version;

if @@ROWCOUNT = 0 
begin
rollback tran;
throw 50006, N'Conflict: the record was changed by someone else.', 1;
end

if @old <> @new_status_id
insert dbo.work_item_history(
work_item_id, 
session_id, 
old_status_id, 
new_status_id
)
values (
@work_item_id,
@sid,
@old,
@new_status_id
);
commit;
end
GO

