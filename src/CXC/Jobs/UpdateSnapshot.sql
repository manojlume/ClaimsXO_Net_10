USE [msdb]
GO

/****** Object:  Job [LDM_UpdateSnapshot]    Script Date: 10/5/2017 10:36:40 AM ******/
BEGIN TRANSACTION
DECLARE @ReturnCode INT
SELECT @ReturnCode = 0
/****** Object:  JobCategory [[Uncategorized (Local)]]    Script Date: 10/5/2017 10:36:40 AM ******/
IF NOT EXISTS (SELECT name FROM msdb.dbo.syscategories WHERE name=N'[Uncategorized (Local)]' AND category_class=1)
BEGIN
EXEC @ReturnCode = msdb.dbo.sp_add_category @class=N'JOB', @type=N'LOCAL', @name=N'[Uncategorized (Local)]'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

END

DECLARE @jobId BINARY(16)
EXEC @ReturnCode =  msdb.dbo.sp_add_job @job_name=N'LDM_UpdateSnapshot', 
		@enabled=1, 
		@notify_level_eventlog=2, 
		@notify_level_email=2, 
		@notify_level_netsend=0, 
		@notify_level_page=0, 
		@delete_level=0, 
		@description=N'No description available.', 
		@category_name=N'[Uncategorized (Local)]', 
		@owner_login_name=N'XOPF\Administrator', 
		@notify_email_operator_name=N'CXC', @job_id = @jobId OUTPUT
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Cleanup Snapshot]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Cleanup Snapshot', 
		@step_id=1, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'delete from cxc.dbo.Snapshot;', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ClaimsReceivedPerMonth for TASC]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ClaimsReceivedPerMonth for TASC', 
		@step_id=2, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ClaimsReceivedPerMonth'' asMetric, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count(*) as Value 
from cxc.dbo.Claim 
where Owner is null 
and CrossOverDate >=  dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''TASC'' 
group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2))))  + cast(DATEPART(m,CrossOverDate) as varchar(2)) 
order by Period asc ;
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ClaimsReceivedPerMonth for GDI]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ClaimsReceivedPerMonth for GDI', 
		@step_id=3, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ClaimsReceivedPerMonth'' asMetric, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count(*) as Value 
from cxc.dbo.Claim 
where Owner is null 
and CrossOverDate >=  dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''GDI'' 
group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2))))  + cast(DATEPART(m,CrossOverDate) as varchar(2)) 
order by Period asc ;', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ClaimsReceivedPerMonth for FlexCorp]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ClaimsReceivedPerMonth for FlexCorp', 
		@step_id=4, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ClaimsReceivedPerMonth'' asMetric, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count(*) as Value 
from cxc.dbo.Claim 
where Owner is null 
and CrossOverDate >=  dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''Flexcorp'' 
group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2))))  + cast(DATEPART(m,CrossOverDate) as varchar(2)) 
order by Period asc; 
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ClaimReceivedPerMonth for PrimePay]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ClaimReceivedPerMonth for PrimePay', 
		@step_id=5, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ClaimsReceivedPerMonth'' asMetric, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count(*) as Value 
from cxc.dbo.Claim 
where Owner is null 
and CrossOverDate >=  dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''PrimePay''
group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2))))  + cast(DATEPART(m,CrossOverDate) as varchar(2)) 
order by Period asc ;', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ParticipantsWithClaimsPerMonth for TASC]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ParticipantsWithClaimsPerMonth for TASC', 
		@step_id=6, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ParticipantsReimbursedPerMonth'' as Metric , cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count (distinct PayorId ) as Value
from cxc.dbo.Claim 
where CrossOverDate >=  dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''TASC''
and Processed in  ( SELECT distinct Name from Flag  WHERE Type in(''Complete'', ''Manual'')  AND TPAId in (''CXC'' , ''TASC'' ) )  
group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2))  
order by Period asc; 
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ParticipantsWithClaimsPerMonth for GDI]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ParticipantsWithClaimsPerMonth for GDI', 
		@step_id=7, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ParticipantsReimbursedPerMonth'' as Metric , cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count (distinct PayorId ) as Value
from cxc.dbo.Claim 
where CrossOverDate >=  dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''GDI''
and Processed in  (
 	select distinct Name from Flag  
	 where Type in (''Complete'', ''Manual'')  
	 and TPAId=''GDI''
	 union  
	 select distinct Name from Flag  
	 where TPAId =''CXC''  
	 and Type in (''Complete'', ''Manual'')  
	 and Name not in (  
		 select distinct Name from Flag 
		 where TPAId=''GDI''
		 and Type not in (''Complete'', ''Manual''))  

)
group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2))  
order by Period asc ;
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ParticipantsWithClaimsPerMonth for FlexCorp]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ParticipantsWithClaimsPerMonth for FlexCorp', 
		@step_id=8, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ParticipantsReimbursedPerMonth'' as Metric , cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count (distinct PayorId ) as Value
from cxc.dbo.Claim 
where CrossOverDate >= dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''Flexcorp''
and Processed in  ( SELECT distinct Name from Flag  WHERE Type in(''Complete'', ''Manual'')  AND TPAId in (''CXC'' , ''Flexcorp'' ) )  
group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2))  
order by Period asc;
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [Calculate ParticipantsWithClaimsPerMonth for PrimePay]    Script Date: 10/5/2017 10:36:40 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'Calculate ParticipantsWithClaimsPerMonth for PrimePay', 
		@step_id=9, 
		@cmdexec_success_code=0, 
		@on_success_action=1, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.Snapshot (TPAId, CarrierId, Metric, Period, Value)
select tpaid, carrierid, ''ParticipantsReimbursedPerMonth'' as Metric , cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2)) as Period, count (distinct PayorId ) as Value
from cxc.dbo.Claim 
where CrossOverDate >=  dateadd (day, 1 , dateadd (year, -1, GETDATE()))
and CrossOverDate <= GETDATE()
and TpaId = ''PrimePay''
and Processed in  ( 
 								select distinct Name from Flag  
								 where Type in (''Complete'', ''Manual'')  
								 and TPAId=''PrimePay''
								 union  
								 select distinct Name from Flag  
								 where TPAId =''CXC''  
								 and Type in (''Complete'', ''Manual'')  
								 and Name not in (  
										 select distinct Name from Flag 
										 where TPAId=''PrimePay''
										 and Type not in (''Complete'', ''Manual''))
)

group by tpaid, carrierid, cast(DATEPART(year,CrossOverDate) as varchar(4)) + ''-'' + REPLICATE(''0'', 2 - LEN(cast(DATEPART(m,CrossOverDate) as varchar(2)))) + cast(DATEPART(m,CrossOverDate) as varchar(2))  
order by Period asc ;
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'LDM_UpdateSnapshot', 
		@enabled=1, 
		@freq_type=32, 
		@freq_interval=8, 
		@freq_subday_type=1, 
		@freq_subday_interval=0, 
		@freq_relative_interval=16, 
		@freq_recurrence_factor=1, 
		@active_start_date=20120911, 
		@active_end_date=99991231, 
		@active_start_time=222000, 
		@active_end_time=235959, 
		@schedule_uid=N'bc3835d1-873a-4377-be30-27fd68a90169'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
COMMIT TRANSACTION
GOTO EndSave
QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
EndSave:

GO

