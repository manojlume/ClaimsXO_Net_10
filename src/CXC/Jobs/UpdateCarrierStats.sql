USE [msdb]
GO

/****** Object:  Job [Daily_UpdateCarrierStats]    Script Date: 10/5/2017 10:34:57 AM ******/
BEGIN TRANSACTION
DECLARE @ReturnCode INT
SELECT @ReturnCode = 0
/****** Object:  JobCategory [[Uncategorized (Local)]]    Script Date: 10/5/2017 10:34:57 AM ******/
IF NOT EXISTS (SELECT name FROM msdb.dbo.syscategories WHERE name=N'[Uncategorized (Local)]' AND category_class=1)
BEGIN
EXEC @ReturnCode = msdb.dbo.sp_add_category @class=N'JOB', @type=N'LOCAL', @name=N'[Uncategorized (Local)]'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

END

DECLARE @jobId BINARY(16)
EXEC @ReturnCode =  msdb.dbo.sp_add_job @job_name=N'Daily_UpdateCarrierStats', 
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
/****** Object:  Step [InsertCarrier]    Script Date: 10/5/2017 10:34:57 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'InsertCarrier', 
		@step_id=1, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'insert into cxc.dbo.CarrierTrail(TPAId, CarrierId, FirstCrossoverDate) 
select tpaid, carrierid, MIN(crossoverdate) as FirstCrossoverDate 
from cxc.dbo.Claim 
where Not exists (select * from CarrierTrail where CarrierTrail.TPAId= Claim.TPAId and CarrierTrail.CarrierId=Claim.CarrierId)
group by TPAId, CarrierId 
having MIN(crossoverdate) = convert(varchar(10), GETDATE(),101)


', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [UpdateGroupCount]    Script Date: 10/5/2017 10:34:57 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'UpdateGroupCount', 
		@step_id=2, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'update cxc.dbo.CarrierTrail set LastUpdatedDate=getdate(), GroupCount= (select  COUNT (distinct EIN) as gcount from cxc.dbo.Claim
where Owner is null
and Claim.TPAId=CarrierTrail.TPAId
and Claim.CarrierId=CarrierTrail.CarrierId
and CrossOverDate>=CONVERT(varchar(10), DATEADD(DAY, 1-(DAY(DATEADD(MONTH, 1, DATEADD(month,-12, getdate())))),   DATEADD(MONTH, 1, DATEADD(month,-12, getdate()))), 101)
and CrossOverDate<=CONVERT(varchar(10), DATEADD(DAY, -(DAY(DATEADD(MONTH, 1, GETDATE()))),   DATEADD(MONTH, 1, GETDATE())),101)
group by TPAId, CarrierId);', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [UpdateParticipantCount]    Script Date: 10/5/2017 10:34:57 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'UpdateParticipantCount', 
		@step_id=3, 
		@cmdexec_success_code=0, 
		@on_success_action=3, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'update cxc.dbo.CarrierTrail set LastUpdatedDate=getdate(), ParticipantCount= (select  COUNT (distinct PayorId) as gcount from cxc.dbo.Claim
where Owner is null
and Claim.TPAId=CarrierTrail.TPAId
and Claim.CarrierId=CarrierTrail.CarrierId
and CrossOverDate>=CONVERT(varchar(10), DATEADD(DAY, 1-(DAY(DATEADD(MONTH, 1, DATEADD(month,-12, getdate())))),   DATEADD(MONTH, 1, DATEADD(month,-12, getdate()))), 101)
and CrossOverDate<=CONVERT(varchar(10), DATEADD(DAY, -(DAY(DATEADD(MONTH, 1, GETDATE()))),   DATEADD(MONTH, 1, GETDATE())),101)
group by TPAId, CarrierId);
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [UpdateClaimCount]    Script Date: 10/5/2017 10:34:57 AM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'UpdateClaimCount', 
		@step_id=4, 
		@cmdexec_success_code=0, 
		@on_success_action=1, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'update cxc.dbo.CarrierTrail set LastUpdatedDate=getdate(), ClaimCount= (select  COUNT (Id ) as gcount from cxc.dbo.Claim
where Owner is null
and Claim.TPAId=CarrierTrail.TPAId
and Claim.CarrierId=CarrierTrail.CarrierId
and CrossOverDate>=CONVERT(varchar(10), DATEADD(DAY, 1-(DAY(DATEADD(MONTH, 1, DATEADD(month,-12, getdate())))),   DATEADD(MONTH, 1, DATEADD(month,-12, getdate()))), 101)
and CrossOverDate<=CONVERT(varchar(10), DATEADD(DAY, -(DAY(DATEADD(MONTH, 1, GETDATE()))),   DATEADD(MONTH, 1, GETDATE())),101)
group by TPAId, CarrierId)', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'Daily_UpdateCarrierStats', 
		@enabled=1, 
		@freq_type=4, 
		@freq_interval=1, 
		@freq_subday_type=1, 
		@freq_subday_interval=0, 
		@freq_relative_interval=0, 
		@freq_recurrence_factor=0, 
		@active_start_date=20120910, 
		@active_end_date=99991231, 
		@active_start_time=221500, 
		@active_end_time=235959, 
		@schedule_uid=N'cd7d9f44-edc0-4769-a731-3b97791c0a02'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
COMMIT TRANSACTION
GOTO EndSave
QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
EndSave:

GO

