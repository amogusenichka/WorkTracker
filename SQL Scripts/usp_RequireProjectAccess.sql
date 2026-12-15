USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_RequireProjectAccess]    Дата створення скрипту: 12.12.2026 16:22:29 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_RequireProjectAccess]
@employee_id int,
@project_id int,
@required_level tinyint,
@level tinyint output
as
begin
set nocount on;
select @level = ar.access_level
from dbo.employees e
join dbo.access_roles ar on ar.access_level = e.access_role_id
where e.employee_id = @employee_id;

if @level is null or @level < @required_level
throw 50003, N'Insufficient rights.', 1;
if @level < 4 and not exists (select 1 from dbo.project_employee where project_id = @project_id and employee_id = @employee_id)
throw 50007, N'No access to this project', 1;
end
GO

