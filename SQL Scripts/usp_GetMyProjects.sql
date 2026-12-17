USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_GetMyProjects]    Дата створення скрипту: 17.12.2026 22:22:26 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create   procedure [dbo].[usp_GetMyProjects] 
@token varbinary(32)
as
begin

set nocount on;
declare @sid bigint, @emp int;
exec dbo.usp_ValidateSession @token, 1, @sid output, @emp output;

select p.project_id, p.project_name, p.is_secure, p.is_linear, p.is_dynamic_date, p.is_limited, p.project_start, p.project_end, p.max_tasks, p.max_subtasks
from dbo.projects p
where exists (
select 1
from dbo.employees e
join dbo.access_roles ar on ar.access_role_id = e.access_role_id
where e.employee_id = @emp and ar.access_level = 4)
or
exists (
select 1 
from dbo.project_employee pe
where pe.project_id = p.project_id and pe.employee_id = @emp)
order by p.project_name;
end
GO

