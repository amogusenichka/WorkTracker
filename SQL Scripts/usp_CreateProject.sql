USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_CreateProject]    Дата створення скрипту: 21.12.2026 12:49:17 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_CreateProject]
@token varbinary(32),
@name nvarchar(200),
@responsible_login nvarchar(50) = null,
@is_linear bit,
@is_dynamic_dates bit,
@project_start date = null,
@project_end date = null,
@is_limited bit,
@max_tasks int = null,
@max_subtasks int = null,
@members dbo.IdList readonly
as
begin
set nocount on;
set xact_abort on;
declare @sid bigint, @emp int, @level tinyint, @responsible int, @project_id int;
exec dbo.usp_ValidateSession @token, 3, @sid output, @emp output;

select @level = ar.access_level
from dbo.employees e
join dbo.access_roles ar on ar.access_role_id = e.access_role_id
where e.employee_id = @emp;

set @name = ltrim(rtrim(@name));
if @name is null or @name = N'' throw 50012, N'Project name is required.', 1;

if @level >= 4
begin
select @responsible = e.employee_id
from dbo.employees e
join dbo.access_roles ar on ar.access_role_id = e.access_role_id
where e.login = @responsible_login and e.is_active = 1 and ar.access_level >= 3;

if @responsible is null
throw 50014, N'Responsible employee not found or cannot manage projects.', 1;
end
else
set @responsible = @emp;

if @is_dynamic_dates = 1
begin
set @project_start = null;
set @project_end = null;
end
else if @project_start is null or @project_end is null or @project_end < @project_start
throw 50015, N'Invalid project dates.', 1;

if @is_limited = 0
begin
set @max_tasks = null;
set @max_subtasks = null;
end
else if isnull(@max_tasks, 0) < 1 or isnull(@max_subtasks, 0) < 1
throw 50015, N'Invalid task limits.', 1;

begin try
	begin tran;

insert dbo.projects (project_name, is_secure, is_linear, is_dynamic_date, project_start, project_end, is_limited, max_tasks, max_subtasks, created_by)
values (@name, 0, @is_linear, @is_dynamic_dates, @project_start, @project_end, @is_limited, @max_tasks, @max_subtasks, @responsible);
set @project_id = SCOPE_IDENTITY();

insert dbo.project_employee(project_id, employee_id)
select @project_id, x.employee_id
from(
select @responsible as employee_id
union
select e.employee_id
from dbo.employees e
join @members m on m.id = e.employee_id
where e.is_active = 1) x;

insert dbo.project_audit (project_id, session_id, action, details)
values (@project_id, @sid, 'ProjectCreate', N'responsible_id=' + cast(@responsible as nvarchar(10)));

	commit;
end try
begin
catch
if @@TRANCOUNT > 0 rollback;
if ERROR_NUMBER() in (2601, 2627)
throw 50013, N'Project name already exists.', 1;
throw;
end
catch;

select p.project_id, p.project_name, p.is_secure, p.is_linear, p.is_dynamic_date, p.project_start, p.project_end, p.is_limited, p.max_tasks, p.max_subtasks
from dbo.projects p
where p.project_id = @project_id
end 
GO


