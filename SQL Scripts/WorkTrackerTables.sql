USE [WorkTracker]
GO

/****** Об'єкт:  Table [dbo].[access_roles]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[access_roles](
	[access_role_id] [tinyint] NOT NULL,
	[role_code] [varchar](4) NOT NULL,
	[access_level] [tinyint] NOT NULL,
	[description] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[access_role_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[access_level] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[role_code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'кт:  Table [dbo].[business_roles]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[business_roles](
	[business_role_id] [int] IDENTITY(1,1) NOT NULL,
	[name_uk] [nvarchar](100) NOT NULL,
	[name_en] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[business_role_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[name_en] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[name_uk] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[calendar_days]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[calendar_days](
	[day_date] [date] NOT NULL,
	[is_working] [bit] NOT NULL,
	[note] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[day_date] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[employees]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[employees](
	[employee_id] [int] IDENTITY(1,1) NOT NULL,
	[login] [nvarchar](50) NOT NULL,
	[password_salt] [binary](16) NOT NULL,
	[password_hash] [binary](32) NOT NULL,
	[access_role_id] [tinyint] NOT NULL,
	[business_role_id] [int] NOT NULL,
	[is_active] [bit] NOT NULL,
	[created_at] [datetime2](0) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[employee_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[login] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[project_audit]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[project_audit](
	[audit_id] [bigint] IDENTITY(1,1) NOT NULL,
	[project_id] [int] NOT NULL,
	[session_id] [bigint] NOT NULL,
	[action] [varchar](30) NOT NULL,
	[details] [nvarchar](400) NULL,
	[created_at] [datetime2](0) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[audit_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[project_employee]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[project_employee](
	[project_id] [int] NOT NULL,
	[employee_id] [int] NOT NULL,
 CONSTRAINT [PK_project_employee] PRIMARY KEY CLUSTERED 
(
	[project_id] ASC,
	[employee_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[projects]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[projects](
	[project_id] [int] IDENTITY(1,1) NOT NULL,
	[project_name] [nvarchar](200) NOT NULL,
	[is_secure] [bit] NOT NULL,
	[is_linear] [bit] NOT NULL,
	[is_dynamic_date] [bit] NOT NULL,
	[is_limited] [bit] NOT NULL,
	[project_start] [date] NULL,
	[project_end] [date] NULL,
	[created_by] [int] NOT NULL,
	[created_at] [datetime2](0) NOT NULL,
	[max_tasks] [tinyint] NULL,
	[max_subtasks] [tinyint] NULL
PRIMARY KEY CLUSTERED 
(
	[project_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[sessions]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[sessions](
	[session_id] [bigint] IDENTITY(1,1) NOT NULL,
	[token_hash] [binary](32) NOT NULL,
	[employee_id] [int] NOT NULL,
	[created_at] [datetime2](0) NOT NULL,
	[expires_at] [datetime2](0) NOT NULL,
	[revoked_at] [datetime2](0) NULL,
	[client_host] [nvarchar](128) NULL,
	[os_user] [nvarchar](128) NULL,
	[client_address] [varchar](48) NULL,
PRIMARY KEY CLUSTERED 
(
	[session_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[token_hash] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[statuses]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[statuses](
	[status_id] [tinyint] NOT NULL,
	[status_code] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[status_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[status_code] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[work_item_history]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[work_item_history](
	[history_id] [bigint] IDENTITY(1,1) NOT NULL,
	[work_item_id] [int] NOT NULL,
	[session_id] [bigint] NOT NULL,
	[old_status_id] [tinyint] NULL,
	[new_status_id] [tinyint] NOT NULL,
	[changed_at] [datetime2](0) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[history_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Об'єкт:  Table [dbo].[work_items]    Дата створення скрипту: 12.12.2026 16:17:31 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[work_items](
	[work_item_id] [int] IDENTITY(1,1) NOT NULL,
	[project_id] [int] NOT NULL,
	[parent_id] [int] NULL,
	[order_no] [int] NOT NULL,
	[name] [nvarchar](200) NOT NULL,
	[employee_id] [int] NULL,
	[planned_start] [date] NOT NULL,
	[planned_end] [date] NOT NULL,
	[actual_start] [date] NULL,
	[actual_end] [date] NULL,
	[status_id] [tinyint] NULL,
	[row_version] [timestamp] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[work_item_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_wi_order] UNIQUE NONCLUSTERED 
(
	[project_id] ASC,
	[parent_id] ASC,
	[order_no] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[employees] ADD  DEFAULT ((1)) FOR [is_active]
GO

ALTER TABLE [dbo].[employees] ADD  DEFAULT (sysdatetime()) FOR [created_at]
GO

ALTER TABLE [dbo].[project_audit] ADD  DEFAULT (sysdatetime()) FOR [created_at]
GO

ALTER TABLE [dbo].[projects] ADD  DEFAULT ((0)) FOR [is_secure]
GO

ALTER TABLE [dbo].[projects] ADD  DEFAULT ((0)) FOR [is_linear]
GO

ALTER TABLE [dbo].[projects] ADD  DEFAULT ((1)) FOR [is_dynamic_date]
GO

ALTER TABLE [dbo].[projects] ADD  DEFAULT (sysdatetime()) FOR [created_at]
GO

ALTER TABLE [dbo].[sessions] ADD  DEFAULT (sysdatetime()) FOR [created_at]
GO

ALTER TABLE [dbo].[work_item_history] ADD  DEFAULT (sysdatetime()) FOR [changed_at]
GO

ALTER TABLE [dbo].[employees]  WITH CHECK ADD FOREIGN KEY([access_role_id])
REFERENCES [dbo].[access_roles] ([access_role_id])
GO

ALTER TABLE [dbo].[employees]  WITH CHECK ADD FOREIGN KEY([business_role_id])
REFERENCES [dbo].[business_roles] ([business_role_id])
GO

ALTER TABLE [dbo].[project_audit]  WITH CHECK ADD FOREIGN KEY([project_id])
REFERENCES [dbo].[projects] ([project_id])
GO

ALTER TABLE [dbo].[project_audit]  WITH CHECK ADD FOREIGN KEY([session_id])
REFERENCES [dbo].[sessions] ([session_id])
GO

ALTER TABLE [dbo].[project_employee]  WITH CHECK ADD FOREIGN KEY([employee_id])
REFERENCES [dbo].[employees] ([employee_id])
GO

ALTER TABLE [dbo].[project_employee]  WITH CHECK ADD FOREIGN KEY([project_id])
REFERENCES [dbo].[projects] ([project_id])
GO

ALTER TABLE [dbo].[projects]  WITH CHECK ADD FOREIGN KEY([created_by])
REFERENCES [dbo].[employees] ([employee_id])
GO

ALTER TABLE [dbo].[sessions]  WITH CHECK ADD FOREIGN KEY([employee_id])
REFERENCES [dbo].[employees] ([employee_id])
GO

ALTER TABLE [dbo].[work_item_history]  WITH CHECK ADD FOREIGN KEY([new_status_id])
REFERENCES [dbo].[statuses] ([status_id])
GO

ALTER TABLE [dbo].[work_item_history]  WITH CHECK ADD FOREIGN KEY([old_status_id])
REFERENCES [dbo].[statuses] ([status_id])
GO

ALTER TABLE [dbo].[work_item_history]  WITH CHECK ADD FOREIGN KEY([session_id])
REFERENCES [dbo].[sessions] ([session_id])
GO

ALTER TABLE [dbo].[work_item_history]  WITH CHECK ADD FOREIGN KEY([work_item_id])
REFERENCES [dbo].[work_items] ([work_item_id])
GO

ALTER TABLE [dbo].[work_items]  WITH CHECK ADD FOREIGN KEY([parent_id])
REFERENCES [dbo].[work_items] ([work_item_id])
GO

ALTER TABLE [dbo].[work_items]  WITH CHECK ADD FOREIGN KEY([project_id])
REFERENCES [dbo].[projects] ([project_id])
GO

ALTER TABLE [dbo].[work_items]  WITH CHECK ADD FOREIGN KEY([status_id])
REFERENCES [dbo].[statuses] ([status_id])
GO

ALTER TABLE [dbo].[work_items]  WITH CHECK ADD  CONSTRAINT [FK_wi_project_employee] FOREIGN KEY([project_id], [employee_id])
REFERENCES [dbo].[project_employee] ([project_id], [employee_id])
GO

ALTER TABLE [dbo].[work_items] CHECK CONSTRAINT [FK_wi_project_employee]
GO

ALTER TABLE [dbo].[projects]  WITH CHECK ADD  CONSTRAINT [CK_projects_dates] CHECK  (([is_dynamic_date]=(1) AND [project_start] IS NULL AND [project_end] IS NULL OR [is_dynamic_date]=(0) AND [project_start] IS NOT NULL AND [project_end] IS NOT NULL AND [project_end]>=[project_start]))
GO

ALTER TABLE [dbo].[projects] CHECK CONSTRAINT [CK_projects_dates]
GO

ALTER TABLE [dbo].[sessions]  WITH CHECK ADD  CONSTRAINT [CK_sessions_date] CHECK  (([expires_at]>[created_at]))
GO

ALTER TABLE [dbo].[sessions] CHECK CONSTRAINT [CK_sessions_date]
GO

ALTER TABLE [dbo].[work_items]  WITH CHECK ADD  CONSTRAINT [CK_wi_actual] CHECK  (([actual_end] IS NULL OR [actual_start] IS NOT NULL AND [actual_end]>=[actual_start]))
GO

ALTER TABLE [dbo].[work_items] CHECK CONSTRAINT [CK_wi_actual]
GO

ALTER TABLE [dbo].[work_items]  WITH CHECK ADD  CONSTRAINT [CK_wi_leaf] CHECK  (([parent_id] IS NULL AND [employee_id] IS NULL AND [status_id] IS NULL AND [actual_start] IS NULL AND [actual_end] IS NULL OR [parent_id] IS NOT NULL AND [employee_id] IS NOT NULL AND [status_id] IS NOT NULL))
GO

ALTER TABLE [dbo].[work_items] CHECK CONSTRAINT [CK_wi_leaf]
GO

ALTER TABLE [dbo].[work_items]  WITH CHECK ADD  CONSTRAINT [CK_wi_planned] CHECK  (([planned_end]>=[planned_start]))
GO

ALTER TABLE [dbo].[work_items] CHECK CONSTRAINT [CK_wi_planned]
GO


