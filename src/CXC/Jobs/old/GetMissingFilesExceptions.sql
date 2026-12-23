USE [msdb]
GO

/****** Object:  Job [Mon_GetMissingFilesExceptions]    Script Date: 10/22/2013 10:46:05 ******/
BEGIN TRANSACTION
DECLARE @ReturnCode INT
SELECT @ReturnCode = 0
/****** Object:  JobCategory [[Uncategorized (Local)]]]    Script Date: 10/22/2013 10:46:05 ******/
IF NOT EXISTS (SELECT name FROM msdb.dbo.syscategories WHERE name=N'[Uncategorized (Local)]' AND category_class=1)
BEGIN
EXEC @ReturnCode = msdb.dbo.sp_add_category @class=N'JOB', @type=N'LOCAL', @name=N'[Uncategorized (Local)]'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

END

DECLARE @jobId BINARY(16)
EXEC @ReturnCode =  msdb.dbo.sp_add_job @job_name=N'Mon_GetMissingFilesExceptions', 
		@enabled=1, 
		@notify_level_eventlog=2, 
		@notify_level_email=0, 
		@notify_level_netsend=0, 
		@notify_level_page=0, 
		@delete_level=0, 
		@description=N'No description available.', 
		@category_name=N'[Uncategorized (Local)]', 
		@owner_login_name=N'DB01\Administrator', @job_id = @jobId OUTPUT
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [GetData]    Script Date: 10/22/2013 10:46:05 ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'GetData', 
		@step_id=1, 
		@cmdexec_success_code=0, 
		@on_success_action=1, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'DECLARE @i INT;
SET @i = (select count(*) from (select distinct FileTypeId from cxc.dbo.Claim where TPAId=''TASC'' and  Crossoverdate>=''20120301'' and FileTypeId <> ''BCBSMAMedicalRecoveryClaim_Ins'' 
except
select distinct FileTypeId from cxc.dbo.Claim where TPAId=''TASC'' and  Crossoverdate>=''20120104'' and Crossoverdate > GETDATE()-8) as a );
IF @i > 0
BEGIN
EXEC msdb.dbo.sp_send_dbmail
    @profile_name = ''AWS'',
    @recipients = ''alerts@cxcnetwork.com'',
    @query = ''select distinct FileTypeId from cxc.dbo.Claim where TPAId=''''TASC'''' and  Crossoverdate>=''''20120301'''' and FileTypeId <> ''''BCBSMAMedicalRecoveryClaim_Ins'''' 
except
select distinct FileTypeId from cxc.dbo.Claim where TPAId=''''TASC'''' and  Crossoverdate>=''''20120301'''' and Crossoverdate > GETDATE()-8'',
    @subject = ''Weekly Missing Files Report'',
    @body = ''These processes did not run this week '',
    @attach_query_result_as_file = 0 ;	
END
', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'Mon_GetMissingFilesExceptions', 
		@enabled=1, 
		@freq_type=8, 
		@freq_interval=2, 
		@freq_subday_type=1, 
		@freq_subday_interval=0, 
		@freq_relative_interval=0, 
		@freq_recurrence_factor=1, 
		@active_start_date=20110817, 
		@active_end_date=99991231, 
		@active_start_time=60000, 
		@active_end_time=235959, 
		@schedule_uid=N'fe99efc0-e563-487b-b1fe-1e0fb3d739f4'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
COMMIT TRANSACTION
GOTO EndSave
QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
EndSave:

GO

