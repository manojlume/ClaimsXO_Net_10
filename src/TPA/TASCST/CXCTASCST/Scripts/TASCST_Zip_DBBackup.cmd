@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call TASCST_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Compress DB backup" -m "Beginning Compress DB backup" !CXC_SMTP_CONN_STRING!

set operationName="Compress Database backups"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i TASCST_Insert_OperationState.sql > nul


for /f "usebackq delims= " %%i in (`
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h -1 -W -f o:437 -Q "SET NOCOUNT ON; EXEC xp_cmdshell 'dir /b !CXC_DB_BACKUP_FOLDER!\*.bak';" 
`) do (
    if not "%%i"=="" (
		if /I not "%%i"=="NULL"  if not  "%%i"=="File" (

			echo %%i
			set rarFileName=%%~ni.rar
			set rarFileNameWithPath=!CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!
			echo Started compressing database backup "%%i"...	
			echo !rarFileName!
			echo '!CXC_RAR_EXE_WITH_PATH! a -m2 !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName! !CXC_DB_BACKUP_FOLDER!\%%i'
			echo here 1  !CXC_SQL_CMD_CONN_STRING!
			echo here 2
			sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h-1 -Q "DECLARE @Result int; EXEC @Result = xp_cmdshell '!CXC_RAR_EXE_WITH_PATH! a -m2 !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName! !CXC_DB_BACKUP_FOLDER!\%%i',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 6, @Result); " 
			if errorlevel 1 goto COMPRESSFAILED
			echo %DATE%_%TIME%: Compressed Backup successfully
			%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Zipped Database backup" -m "Zipped Database backup %%i" !CXC_SMTP_CONN_STRING!	
			
			
		
			echo Started deleting database backup "%%i"...
			echo del !CXC_DB_BACKUP_FOLDER!\%%i			
			sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h-1 -Q "SET NOCOUNT ON; DECLARE @Result int; EXEC @Result = xp_cmdshell 'del !CXC_DB_BACKUP_FOLDER!\%%i',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 2, @Result); " 
			if errorlevel 1 goto DELETEBACKUPFAILED
			echo %DATE%_%TIME%: Deleted DB Backup %%i from RDS successfully

		)
    )
)
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i TASCST_Insert_OperationState.sql > nul

goto SCRIPTEND




:COMPRESSFAILED
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Compress failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to compress files" -m " Unable to compress files" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:DELETEBACKUPFAILED
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%: "Delete DB backup failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to compress files" -m " Unable to compress files" !CXC_SMTP_CONN_STRING!
goto TPAERROR






:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i TASCST_Insert_OperationState.sql > nul
goto SCRIPTEND	


:SCRIPTEND
 