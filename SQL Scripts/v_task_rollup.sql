USE [WorkTracker]
GO

/****** Об'єкт:  View [dbo].[v_task_rollup]    Дата створення скрипту: 12.12.2026 16:18:04 ******/ 
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create view [dbo].[v_task_rollup] as
select t.work_item_id as task_id,
	t.project_id,
	count(c.work_item_id) as subtasks_total,
	sum(case when c.status_id = 1 then 1 else 0 end) as subtasks_waiting,
	sum(case when c.status_id = 2 then 1 else 0 end) as subtasks_in_progress,
	sum(case when c.status_id = 3 then 1 else 0 end) as subtasks_done,
	case when count(c.work_item_id) = 0 then 1
		when sum(case when c.status_id = 3 then 1 else 0 end) = count (c.work_item_id) then 3
		when sum(case when c.status_id = 1 then 1 else 0 end) = count (c.work_item_id) then 1
		else 2 end as status_id,
	CAST(100.0 * sum(case when c.status_id = 3 then 1 else 0 end) 
	/nullif(count(c.work_item_id), 0) as decimal(5,2)) as percent_done,
	min(c.actual_start) as actual_start,
	case when count(c.work_item_id) > 0 and sum(case when c.status_id = 3 then 1 else 0 end) = count(c.work_item_id)
	then max(c.actual_end) end as actual_end
from dbo.work_items t left join dbo.work_items c on c.parent_id = t.work_item_id
where t.parent_id is null
group by t.work_item_id, t.project_id;
GO


