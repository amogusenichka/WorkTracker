USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_GetRoleHours]    Дата створення скрипту: 12.12.2026 19:16:21 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_GetRoleHours]
@token varbinary(32),
@project_id int,
@selected dbo.IdList readonly
as
begin

set nocount on;
declare @sid bigint, @emp int;
exec dbo.usp_ValidateSession @token, 1, @sid output, @emp output;
declare @level tinyint;
exec dbo.usp_RequireProjectAccess @emp, @project_id, 1, @level output;

declare @all bit = case when exists (select 1 from @selected) then 0 else 1 end;

select br.name_uk, br.name_en, count(*) as working_days, count(*) * 8 as hours
from (select distinct w.employee_id, c.day_date
from dbo.work_items w join dbo.calendar_days c
on c.day_date between w.planned_start and w.planned_end and c.is_working = 1
where w.project_id = @project_id
and w.employee_id is not null
and (@all = 1 or w.work_item_id in (select id from @selected))) d
join dbo.employees e on e.employee_id = d.employee_id
join dbo.business_roles br on br.business_role_id = e.business_role_id
group by br.name_uk, br.name_en
end
GO

