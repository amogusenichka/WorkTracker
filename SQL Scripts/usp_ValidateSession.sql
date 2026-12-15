USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_ValidateSession]    Дата створення скрипту: 12.12.2026 16:23:21 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE procedure [dbo].[usp_ValidateSession]
@token varbinary(32),
@required_level tinyint,
@session_id bigint output,
@employee_id int output
as
begin
set nocount on;
declare @level tinyint;
select @session_id = null, @employee_id = null;

select @session_id = s.session_id, @employee_id = s.employee_id, @level = ar.access_level
from dbo.sessions s
join dbo.employees e on e.employee_id = s.employee_id
join dbo.access_roles ar on ar.access_role_id = e.access_role_id
where s.token_hash = HASHBYTES('SHA2_256', @token)
and s.revoked_at is null
and s.expires_at > SYSDATETIME()
and e.is_active = 1;

if @session_id is null throw 50002, N'Session is invalid or expired.', 1;
if @level < @required_level throw 50003, N'Insufficient rights.', 1;
end
GO

