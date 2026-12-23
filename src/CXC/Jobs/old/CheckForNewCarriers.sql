USE [msdb]
GO

/****** Object:  Job [Daily_CheckForNewCarriers]    Script Date: 10/22/2013 10:42:38 ******/
BEGIN TRANSACTION
DECLARE @ReturnCode INT
SELECT @ReturnCode = 0
/****** Object:  JobCategory [[Uncategorized (Local)]]]    Script Date: 10/22/2013 10:42:38 ******/
IF NOT EXISTS (SELECT name FROM msdb.dbo.syscategories WHERE name=N'[Uncategorized (Local)]' AND category_class=1)
BEGIN
EXEC @ReturnCode = msdb.dbo.sp_add_category @class=N'JOB', @type=N'LOCAL', @name=N'[Uncategorized (Local)]'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

END

DECLARE @jobId BINARY(16)
EXEC @ReturnCode =  msdb.dbo.sp_add_job @job_name=N'Daily_CheckForNewCarriers', 
		@enabled=1, 
		@notify_level_eventlog=2, 
		@notify_level_email=2, 
		@notify_level_netsend=0, 
		@notify_level_page=0, 
		@delete_level=0, 
		@description=N'No description available.', 
		@category_name=N'[Uncategorized (Local)]', 
		@owner_login_name=N'DB01\Administrator', 
		@notify_email_operator_name=N'CXC', @job_id = @jobId OUTPUT
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [CheckForNewCarriers]    Script Date: 10/22/2013 10:42:39 ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'CheckForNewCarriers', 
		@step_id=1, 
		@cmdexec_success_code=0, 
		@on_success_action=1, 
		@on_success_step_id=0, 
		@on_fail_action=2, 
		@on_fail_step_id=0, 
		@retry_attempts=0, 
		@retry_interval=0, 
		@os_run_priority=0, @subsystem=N'TSQL', 
		@command=N'DECLARE @tableHTML  NVARCHAR(MAX) ;
DECLARE @i INT;
SET @i = (select count(*) from (select * from v_Participants where SenderId = ''TASC'' and CarrierId not in (select distinct carrierid from ParticipantAudit where TPAId = ''TASC'')) as a);
IF @i > 0
BEGIN
SET @tableHTML =
    N''<H3>Participant and Client Count by Carrier</H3>'' +
    N''<table border="0">'' +
    N''<tr align="left"><th>TPA</th><th>Carrier</th>'' +
    N''<th>Clients</th><th>Participants</th>'' +
    CAST ( ( SELECT td = SenderId,       '''',
                    td = CarrierId, '''',
                    td = Clients, '''',
                    td = Participants 
              FROM cxc.dbo.v_participants WHERE SenderId = ''TASC''
              FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'';
EXEC msdb.dbo.sp_send_dbmail @recipients=''alerts@cxcnetwork.com'',
    @profile_name = ''AWS'',
    @subject = ''New Carrier Report'',
    @body = @tableHTML,
    @body_format = ''HTML'' ;
END

', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'Daily_CheckForNewCarriers', 
		@enabled=1, 
		@freq_type=4, 
		@freq_interval=1, 
		@freq_subday_type=1, 
		@freq_subday_interval=0, 
		@freq_relative_interval=0, 
		@freq_recurrence_factor=0, 
		@active_start_date=20120125, 
		@active_end_date=99991231, 
		@active_start_time=124500, 
		@active_end_time=235959, 
		@schedule_uid=N'c8eab813-2ca6-4e00-9013-2fb368b11f6a'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
COMMIT TRANSACTION
GOTO EndSave
QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
EndSave:

GO

