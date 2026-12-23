USE [msdb]
GO

/****** Object:  Job [Mon_ClientExceptionReport]    Script Date: 10/22/2013 10:45:34 ******/
BEGIN TRANSACTION
DECLARE @ReturnCode INT
SELECT @ReturnCode = 0
/****** Object:  JobCategory [[Uncategorized (Local)]]]    Script Date: 10/22/2013 10:45:34 ******/
IF NOT EXISTS (SELECT name FROM msdb.dbo.syscategories WHERE name=N'[Uncategorized (Local)]' AND category_class=1)
BEGIN
EXEC @ReturnCode = msdb.dbo.sp_add_category @class=N'JOB', @type=N'LOCAL', @name=N'[Uncategorized (Local)]'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback

END

DECLARE @jobId BINARY(16)
EXEC @ReturnCode =  msdb.dbo.sp_add_job @job_name=N'Mon_ClientExceptionReport', 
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
/****** Object:  Step [GenerateClientExceptionReport]    Script Date: 10/22/2013 10:45:34 ******/
EXEC @ReturnCode = msdb.dbo.sp_add_jobstep @job_id=@jobId, @step_name=N'GenerateClientExceptionReport', 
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
DECLARE @tableHTML1  NVARCHAR(MAX) ;
DECLARE @tableHTML2  NVARCHAR(MAX) ;
DECLARE @tableHTML3  NVARCHAR(MAX) ;
SET @tableHTML1 =
    N''<H3>Clients we have never received claims for</H3>'' +
    N''<table border="0">'' +
    N''<tr align="left"><th>Carrier</th><th>Employer</th>'' +
    CAST ( ( SELECT distinct td = CarrierId, '''',
                    td = EmployerName, '''' 
              FROM Participant where EIN not in (select distinct ein from claim where TPAId = ''TASC'' except select NULL) 
              FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'';
SET @tableHTML2 =
    N''<H3>Claims not received over the last 30 days</H3>'' +
    N''<table border="0">'' +
    N''<tr align="left"><th>Carrier</th><th>Employer</th><th>ServiceType</th>'' +
    CAST ( ( SELECT distinct td = b.CarrierId, '''',
                    td = p.EmployerName, '''',
                    td = b.ServiceType, '''' 
              FROM Participant P,(
				select distinct carrierid, EIN, ServiceType from Claim  
				where TPAId = ''TASC'' and CrossOverDate > (GETDATE()-365) and CrossOverDate < GETDATE()-30 and EIN is not NULL
				EXCEPT 
				select distinct carrierid, EIN, ServiceType from Claim  
				where TPAId = ''TASC'' and CrossOverDate > GETDATE()-30 and EIN is not NULL
				) as b 
				where b.EIN = P.EIN 
				and b.CarrierId=P.CarrierId
				and b.ServiceType=P.Channel
				order by b.CarrierId, p.EmployerName, b.ServiceType 
              FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'';
SET @tableHTML3 =
    N''<H3>New Client claims received over the last 30 days</H3>'' +
    N''<table border="0">'' +
    N''<tr align="left"><th>Carrier</th><th>Employer</th><th>ServiceType</th>'' +
    CAST ( ( SELECT distinct td = b.CarrierId, '''',
                    td = p.EmployerName, '''',
	   td = b.ServiceType, '''' 
              FROM Participant P,(
				select distinct carrierid, EIN, ServiceType from Claim  
				where TPAId = ''TASC'' and CrossOverDate > GETDATE()-30 and EIN is not NULL  and Processed = ''Y'' 
				EXCEPT 
				select distinct carrierid, EIN, ServiceType from Claim  
				where TPAId = ''TASC'' and CrossOverDate < GETDATE()-30 and EIN is not NULL and Processed = ''Y'' 
				) as b 
				where b.EIN = P.EIN
				and b.CarrierId=P.CarrierId
				and b.ServiceType=P.Channel
				order by b.CarrierId, p.EmployerName, b.ServiceType 
              FOR XML PATH(''tr''), TYPE 
    ) AS NVARCHAR(MAX) ) +
    N''</table>'';
SET @tableHTML = @tableHTML1 + @tableHTML2 + @tableHTML3 ;	
EXEC msdb.dbo.sp_send_dbmail @recipients=''alerts@cxcnetwork.com;tasc_edi@tasconline.com;brad.kessler@tasconline.com'',
    @profile_name = ''AWS'',
    @subject = ''Client Claim Report'',
    @body = @tableHTML,
    @body_format = ''HTML'' ;


', 
		@database_name=N'cxc', 
		@flags=0
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_update_job @job_id = @jobId, @start_step_id = 1
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobschedule @job_id=@jobId, @name=N'Mon_ClientExceptionReport', 
		@enabled=1, 
		@freq_type=8, 
		@freq_interval=2, 
		@freq_subday_type=1, 
		@freq_subday_interval=0, 
		@freq_relative_interval=0, 
		@freq_recurrence_factor=1, 
		@active_start_date=20120323, 
		@active_end_date=99991231, 
		@active_start_time=61500, 
		@active_end_time=235959, 
		@schedule_uid=N'76a4498d-0bf8-40e4-b7f8-0fc2cfdbc8ff'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
EXEC @ReturnCode = msdb.dbo.sp_add_jobserver @job_id = @jobId, @server_name = N'(local)'
IF (@@ERROR <> 0 OR @ReturnCode <> 0) GOTO QuitWithRollback
COMMIT TRANSACTION
GOTO EndSave
QuitWithRollback:
    IF (@@TRANCOUNT > 0) ROLLBACK TRANSACTION
EndSave:

GO

