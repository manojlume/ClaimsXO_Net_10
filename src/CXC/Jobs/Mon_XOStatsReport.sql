USE [msdb]
GO

/****** Object:  Job [Mon_XOStatsReport]    Script Date: 10/24/2019 3:50:16 PM ******/
BEGIN TRANSACTION
DECLARE @ReturnCode INT
SELECT @ReturnCode = 0
/****** Object:  JobCategory [[Uncategorized (Local)]]    Script Date: 10/24/2019 3:50:16 PM ******/
IF NOT EXISTS (SELECT name FROM msdb.dbo.syscategories WHERE name=N'[Uncategorized (Local)]' AND category_class=1)
BEGIN
EXEC @ReturnCode = msdb.dbo.sp_add_category @class=N'JOB', @type=N'LOCAL', @name=N'[Uncategorized (Local)]'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

END

DECLARE @jobId BINARY(16)
EXEC @ReturnCode =  msdb.dbo.sp_add_job @job_name=N'Mon_XOStatsReport', 
		@enabled=1, 
		@notify_level_eventlog=2, 
		@notify_level_email=0, 
		@notify_level_netsend=0, 
		@notify_level_page=0, 
		@delete_level=0, 
		@description=N'No description available.', 
		@category_name=N'[Uncategorized (Local)]', 
		@owner_login_name=N'XOPF\Administrator', @job_id = @jobId OUTPUT
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
/****** Object:  Step [SendAllXOStats]    Script Date: 10/24/2019 3:50:16 PM ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'SendAllXOStats', 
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
SET @tableHTML =
    N''<H3>ClaimsXO</H3>'' +
    N''<table border="0">'' +
    N''<tr align="left"><th>TPA</th>'' +
    N''<th>ParticipantCount</th>'' +
    CAST ( ( SELECT td = TPAId, '' '', td = MAX(Value), '' ''
              FROM cxc.dbo.Metric 
			  WHERE Type=''Dashboard''
			  AND Name=''TotalParticipants''
			  AND DATEPART(YEAR,AsOnDate)=DATEPART(YEAR,GETDATE()) and DATEPART(MONTH,AsOnDate)=DATEPART(MONTH,GETDATE())
			  GROUP BY TPAId
              FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'' +
	N''<BR/>'' +
	N''<BR/>'' +
	N''<H3>EligibilityXO</H3>'' +
    N''<table border="0">'' +
    N''<tr align="left"><th>TPA</th>'' +
    N''<th>ParticipantCount</th>'' +
    CAST ( ( SELECT td = TPAId, '' '', td = MAX(Value), '' ''
              FROM eligibilityXO.dbo.Metric 
			  WHERE Type=''Eligibility''
			  AND Name=''AllEmployeesCount''
			  AND DATEPART(YEAR,AsOnDate)=DATEPART(YEAR,GETDATE()) and DATEPART(MONTH,AsOnDate)=DATEPART(MONTH,GETDATE())
			  GROUP BY TPAId
              FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'' + 
	N''<BR/>'' +
	N''<BR/>'' +
	N''<H3>SubstantiationXO-PayFlex</H3>'' +
    N''<table border="0">'' +
    N''<tr align="left"><th>TPA</th>'' +
    N''<th>ParticipantCount</th>'' +
    CAST ( ( SELECT td = TPAId, '' '', td = MAX(Value), '' ''
              FROM xos_wip.dbo.Metric 
			  WHERE Type=''Dashboard''
			  AND Name=''TotalParticipants''
			  AND DATEPART(YEAR,AsOnDate)=DATEPART(YEAR,GETDATE()) and DATEPART(MONTH,AsOnDate)=DATEPART(MONTH,GETDATE())
			  GROUP BY TPAId
              FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'';
	
EXEC msdb.dbo.sp_send_dbmail @recipients=''ramesh@cxcnetwork.com; shiva@cxcnetwork.com; alerts@cxcnetwork.com'',
    @profile_name = ''AWS'',
    @subject = ''XO: Participant Count by TPA Report'',
    @body = @tableHTML,
    @body_format = ''HTML'' ;', 
		@database_name=N'master', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'EndOfMonth', 
		@enabled=1, 
		@freq_type=32, 
		@freq_interval=8, 
		@freq_subday_type=1, 
		@freq_subday_interval=0, 
		@freq_relative_interval=16, 
		@freq_recurrence_factor=1, 
		@active_start_date=20190425, 
		@active_end_date=99991231, 
		@active_start_time=230000, 
		@active_end_time=235959, 
		@schedule_uid=N'7e5ca36e-07b9-43e1-8faa-57360e0d1e8d'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
COMMIT TRANSACTION
GOTO EndSave
QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
EndSave:

GO

