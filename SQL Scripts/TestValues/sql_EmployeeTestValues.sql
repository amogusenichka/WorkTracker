use WorkTracker;
go

if not exists (select 1 from dbo.business_roles where name_en = N'Designer')
insert dbo.business_roles (name_uk, name_en) values (N'Дизайнер', N'Designer');

create table #seed(
login nvarchar(50) collate database_default not null primary key,
pwd nvarchar(100) collate database_default not null,
access_code varchar(4) collate database_default not null,
business_role_en nvarchar(100) collate database_default not null,
is_active bit not null
)

insert #seed (login, pwd, access_code, business_role_en, is_active) values
(N'admin1', N'Test123!', 'ALL', N'Project Manager', 1),
(N'manager1', N'Test123!', 'CRUD', N'Project Manager', 1),
(N'manager2', N'Test123!', 'CRUD', N'Business Analyst', 1),
(N'analyst1', N'Test123!', 'RU', N'Business Analyst', 1),
(N'analyst2', N'Test123!', 'RU', N'Business Analyst', 1),
(N'dev1', N'Test123!', 'RU', N'Developer', 1),
(N'dev2', N'Test123!', 'RU', N'Developer', 1),
(N'dev3', N'Test123!', 'RU', N'Developer', 1),
(N'qa1', N'Test123!', 'RU', N'QA Engineer', 1),
(N'qa2', N'Test123!', 'RU', N'QA Engineer', 1),
(N'designer1', N'Test123!', 'RU', N'Designer', 1),
(N'viewer1', N'Test123!', 'R', N'Business Analyst', 1),
(N'inactive1', N'Test123!', 'RU', N'Developer', 0);

insert dbo.employees (login, password_salt, password_hash, access_role_id, business_role_id, is_active)
select s.login, CONVERT(binary(16), newid()), CONVERT(binary(32), 0),
ar.access_role_id, br.business_role_id, s.is_active
from #seed s
join dbo.access_roles ar on ar.role_code = s.access_code COLLATE SQL_Latin1_General_CP1_CI_AS
join dbo.business_roles br on br.name_en = s.business_role_en COLLATE SQL_Latin1_General_CP1_CI_AS
where not exists (select 1 from dbo.employees e where e.login = s.login COLLATE SQL_Latin1_General_CP1_CI_AS);

update e
set password_hash = HASHBYTES('sha2_256', e.password_salt + convert(varbinary(200), s.pwd)),
is_active = s.is_active
from dbo.employees e
join #seed s on s.login = e.login COLLATE SQL_Latin1_General_CP1_CI_AS;

if exists (select 1 from #seed s where not exists (select 1 from dbo.employees e where e.login = s.login COLLATE SQL_Latin1_General_CP1_CI_AS))
print N'Частина записів не створена, перевірте значення у access_roles та business_roles';

drop table #seed;

select e.employee_id, e.login, ar.role_code as access, br.name_en as business_role, e.is_active
from dbo.employees e
join dbo.access_roles ar on ar.access_role_id = e.access_role_id
join dbo.business_roles br on br.business_role_id = e.business_role_id
order by ar.access_level desc, e.login;

go