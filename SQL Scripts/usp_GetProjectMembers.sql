USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_GetProjectMembers]    Дата створення скрипту: 23.12.2026 16:00:45 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE   procedure [dbo].[usp_GetProjectMembers] @token varbinary(32), @project_id int
as
begin
set nocount on;
declare @sid bigint, @emp int, @level tinyint;
exec dbo.usp_ValidateSession @token, 1, @sid output, @emp output;
exec dbo.usp_RequireProjectAccess @emp, @project_id, 1, @level output;

select e.employee_id, e.login,
ar.role_code as access_role, ar.access_level,
br.name_uk as business_role_uk, br.name_en as business_role_en
from dbo.project_employee pe
join dbo.projects p on p.project_id = pe.project_id
join dbo.employees e on e.employee_id = pe.employee_id
join dbo.access_roles ar on ar.access_role_id = e.access_role_id
join dbo.business_roles br on br.business_role_id = e.business_role_id
where pe.project_id = @project_id
order by e.login;
end
GO


