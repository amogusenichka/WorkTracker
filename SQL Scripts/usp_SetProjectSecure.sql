USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_SetProjectSecure]    Дата створення скрипту: 12.12.2026 16:23:07 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE procedure [dbo].[usp_SetProjectSecure]
@token varbinary(32),
@project_id int,
@is_secure bit
as
begin
set nocount on;
set xact_abort on;
declare @sid bigint, @emp int, @level tinyint, @current bit;
exec dbo.usp_ValidateSession @token, 3, @sid output, @emp output;
select @current = is_secure from dbo.projects where project_id = @project_id;
if @current is null throw 50004, N'Project not found.', 1;
exec dbo.usp_RequireProjectAccess @emp, @project_id, 3, @level output;
if @is_secure = 0 and @level < 4
throw 50010, N'Only ALL can remove Secure.', 1;
if @current <> @is_secure
begin
begin tran;
update dbo.projects set is_secure = @is_secure where project_id = @project_id;
insert dbo.project_audit (project_id, session_id, action)
values (@project_id, @sid, case when @is_secure = 1 then 'SecureOn' else 'SecureOff' end);
commit;
end
end
GO

