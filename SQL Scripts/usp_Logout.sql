USE [WorkTracker]
GO

/****** Об'єкт:  StoredProcedure [dbo].[usp_Logout]    Дата створення скрипту: 12.12.2026 16:22:13 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create procedure [dbo].[usp_Logout] 
@token Varbinary(32)
as
begin
set nocount on;
update dbo.sessions set revoked_at = SYSDATETIME()
where token_hash = HASHBYTES('SHA2_256', @token)
and revoked_at is null;
end
GO

