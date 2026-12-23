USE [msdb]
GO

/****** Object:  Job [Daily_GetInvalidParticipantsInFilterFile]    Script Date: 10/22/2013 10:43:27 ******/
BEGIN TRANSACTION
DECLARE @ReturnCode INT
SELECT @ReturnCode = 0
/****** Object:  JobCategory [[Uncategorized (Local)]]]    Script Date: 10/22/2013 10:43:27 ******/
IF NOT EXISTS (SELECT name FROM msdb.dbo.syscategories WHERE name=N'[Uncategorized (Local)]' AND category_class=1)
BEGIN
EXEC @ReturnCode = msdb.dbo.sp_add_category @class=N'JOB', @type=N'LOCAL', @name=N'[Uncategorized (Local)]'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

END

DECLARE @jobId BINARY(16)
EXEC @ReturnCode =  msdb.dbo.sp_add_job @job_name=N'Daily_GetInvalidParticipantsInFilterFile', 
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
/****** Object:  Step [GetData]    Script Date: 10/22/2013 10:43:27 ******/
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
DECLARE @tableHTML  NVARCHAR(MAX) ;
SET @i = (select COUNT(*) from (select EIN, Participantid, count(*) as C from (select distinct EIN, ParticipantId, TPAParticipantId from cxc.dbo.Participant) as P group by EIN, ParticipantId) as T where C > 1);
IF @i > 0
BEGIN
SET @tableHTML =
    N''<h3>Participants with multiple TASC IDs in today''''s XOFilter</h3>''+
    N''<table border="1">'' +
    N''<tr align="left"><th>Carrier</th>'' +
    N''<th>EIN</th>'' +
    N''<th>TPAParticipantId</th>'' +
    N''<th>First Name</th>'' +
    N''<th>Last Name</th></tr>'' +
    CAST ( ( select distinct 
			td = Carrierid,       '''',
			td = EIN,      '''',      
			td = TPAParticipantId,       '''',   
			td = cxc.dbo.DecryptValue(FirstName),        '''', 
			td = cxc.dbo.DecryptValue(LastName)
			from cxc.dbo.Participant where ParticipantId in (select ParticipantId from (select EIN, Participantid, count(*) as C from (select distinct EIN, ParticipantId, TPAParticipantId from cxc.dbo.Participant) as P group by EIN, ParticipantId) as T where C > 1)
            FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'' ;

EXEC msdb.dbo.sp_send_dbmail
    @execute_query_database =  ''cxc'',
    @body_format =''HTML'' ,
    @body = @tableHTML,

    @profile_name = ''AWS'',
    @recipients = ''alerts@cxcnetwork.com;william.kessler@tasconline.com'',
    @subject = ''CXC: Problem in TASC XOFilter'',
    @attach_query_result_as_file = 0 ;

delete from cxc.dbo.Participant where ParticipantId in (select ParticipantId from (select EIN, Participantid, count(*) as C from (select distinct EIN, ParticipantId, TPAParticipantId from cxc.dbo.Participant) as P group by EIN, ParticipantId) as T where C > 1);

END
', 
		@database_name=N'msdb', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'Daily_GetInvalidParticipantsInFilterFile', 
		@enabled=1, 
		@freq_type=4, 
		@freq_interval=1, 
		@freq_subday_type=1, 
		@freq_subday_interval=0, 
		@freq_relative_interval=0, 
		@freq_recurrence_factor=0, 
		@active_start_date=20111021, 
		@active_end_date=99991231, 
		@active_start_time=124000, 
		@active_end_time=235959, 
		@schedule_uid=N'4d15499d-e589-4963-b1bd-5d80e930c9b3'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
COMMIT TRANSACTION
GOTO EndSave
QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
EndSave:

GO

