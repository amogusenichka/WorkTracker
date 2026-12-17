USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_login]    Дата створення скрипту: 12.12.2026 16:21:54 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_login]
@login nvarchar(50),
@password nvarchar(100),
@client_host nvarchar(128) = null,
@os_user nvarchar(128) = null
as
begin
set nocount on;
declare @emp int;
declare @token varbinary(32) = crypt_gen_random(32);
declare @expires datetime2(0) = dateadd(day, 1, sysdatetime());

select @emp = employee_id
from dbo.employees
where login = @login and is_active = 1
and password_hash = HASHBYTES('SHA2_256', password_salt + CONVERT(varbinary(200), @password));

if @emp is null
begin
waitfor delay '00:00:01';
throw 50001, N'Invalid login or password.', 1;
end

insert dbo.sessions (token_hash, employee_id, expires_at, client_host, os_user, client_address)
values (HASHBYTES('SHA2_256', @token), @emp, @expires,
isnull (@client_host, HOST_NAME()), @os_user,
convert(varchar(48), connectionproperty('client_net_address')));

select e.employee_id, e.login, ar.role_code as access_role, ar.access_level
br.name_uk as business_role_uk, br.name_en as business_role_en,
@token as token, @expires as expires_at
from dbo.employees e
join dbo.access_roles ar on ar.access_role_id = e.access_role_id
join dbo.business_roles br on br.business_role_id = e.business_role_id
where e.employee_id = @emp;
end
GO

