USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_RequireStructureEdit]    Дата створення скрипту: 12.12.2026 16:22:56 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_RequireStructureEdit]
@employee_id int,
@project_id int,
@level tinyint output
as
begin
set nocount on;
declare @secure bit;
select @secure = is_secure from dbo.projects where project_id = @project_id;
if @secure is null throw 50004, N'Project not found.', 1;
exec dbo.usp_RequireProjectAccess @employee_id, @project_id, 3, @level output;
if @secure = 1 throw 50011, N'Project is secured: structure is locked.', 1;
End
GO

