@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call TASCST_SetEnv.cmd

set /a "errorCode=0" 

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Archive Compresssed DB backup" -m "Beginning Archive Compresssed DB backup" !CXC_SMTP_CONN_STRING!

set operationName="Archive Database backup zips"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i TASCST_Insert_OperationState.sql > nul

for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

rem commenting this code for renaming the .rar file for Purge run because we do not run Purge for TASCST as the volume of data is very low to purge it. And its also a new carrier and we only purge data which is 2 years older than current date.
rem set tgtRarFileName=%CXCDB%_!mydate!.rar
rem if "%CXC_PURGE_DATA%"=="true" (
rem 	set tgtRarFileName=%CXCDB%_Purge_!mydate!.rar
rem )


for /f "usebackq delims= " %%i in (`
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h -1 -W -f o:437 -Q "SET NOCOUNT ON; EXEC xp_cmdshell 'dir /b !CXC_DB_BACKUP_ZIP_FOLDER!\%CXCDB%_!mydate!_*.rar';" 
`) do (
    if not "%%i"=="" (
		if /I not "%%i"=="NULL"  if not  "%%i"=="File" (

			set rarFileName=%%i
			echo %DATE%_%TIME%: Archiving !rarFileName! in S3 ...
			sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h-1 -Q "DECLARE @Result int; EXEC @Result = xp_cmdshell '!CXC_AWS_EXE_WITH_PATH! s3 cp  !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!  !CXC_AWS_S3_FOLDER_WITH_PATH!/!rarFileName!',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 3, @Result); " 
			if errorlevel 1 goto ARCHIVEFAILED
			echo %DATE%_%TIME%: Archived Compressed File successfully
			%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Archived Compressed Database backup" -m "Archived Compressed Database backup %%i" !CXC_SMTP_CONN_STRING!	

			
			echo Started deleting compressed database backup !rarFileName!...
			echo del !CXC_DB_BACKUP_FOLDER!\%%i			
			sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h-1 -Q "SET NOCOUNT ON; DECLARE @Result int; EXEC @Result = xp_cmdshell 'del !CXC_DB_BACKUP_ZIP_FOLDER!\%%i',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 2, @Result); " 
			if errorlevel 1 goto DELETEBACKUPFAILED
			echo %DATE%_%TIME%: Deleted DB Backup %%i from RDS successfully

		)
    )
)


sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i TASCST_Insert_OperationState.sql > nul

goto SCRIPTEND





:ARCHIVEFAILED
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Archive failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to compress files" -m " Unable to compress files" !CXC_SMTP_CONN_STRING!
goto TPAERROR




:DELETECOMPRESSEDFAILED
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Delete Compressed File failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to compress files" -m " Unable to compress files" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i TASCST_Insert_OperationState.sql > nul
goto SCRIPTEND	

 
:SCRIPTEND
 




