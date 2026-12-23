@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call DataExtract_SetEnv.cmd


rem --------START-------------------

echo %DATE%_%TIME%: Backup_Compress_Archive worflow Started

set /a "errorCode=0"

for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)
for /f "tokens=1-3 delims=: " %%a in ('time /t') do (set mytime=%%a%%b%%c)
set backupFileName=%CXCDBFORPORTAL%_%mydate%_%mytime%.bak
set rarFileName=%CXCDBFORPORTAL%_%mydate%_%mytime%.rar
set tgtRarFileName=!rarFileName!
if "%CXC_PURGE_DATA%"=="true" (
	set tgtRarFileName=%CXCDBFORPORTAL%_Purge_%mydate%_%mytime%.rar
)



rem BACKUP DATABASE
set operationName="Backup Portal Database After Extract"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

echo %DATE%_%TIME%:8 Backing up Database !CXCDBFORPORTAL! as !backupFileName! in RDS ...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h -1 -Q "BACKUP DATABASE !CXCDBFORPORTAL! TO DISK = N'!CXC_DB_BACKUP_FOLDER!\!backupFileName!' WITH !CXC_DB_BACKUP_OPTIONS!" 
if errorlevel 1 goto BACKUPFAILED
echo %DATE%_%TIME%: Backed up DB successfully
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Backed up Portal DB after workflow" -m "Backed up Portal DB %CXCDBFORPORTAL% after extract" !CXC_SMTP_CONN_STRING!
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul


rem COMPRESS DB BACKUP 
set operationName="Zip Portal Database backups"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

echo %DATE%_%TIME%: Compressing DB Backup !backupFileName! as !rarFileName! in RDS ...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h -1 -Q "DECLARE @Result int; EXEC @Result = xp_cmdshell '!CXC_RAR_EXE_WITH_PATH! a -m2 !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName! !CXC_DB_BACKUP_FOLDER!\!backupFileName!',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 6, @Result); " 
if errorlevel 1 goto COMPRESSFAILED
echo %DATE%_%TIME%: Compressed Backup successfully
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Zipped Portal Database backup" -m "Zipped Portal Database backup !backupFileName!" !CXC_SMTP_CONN_STRING!
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul



rem DELETE DB BACKUP 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h -1 -Q "SET NOCOUNT ON; DECLARE @Result int; EXEC @Result = xp_cmdshell 'del !CXC_DB_BACKUP_FOLDER!\!backupFileName!',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 2, @Result); " 
if errorlevel 1 goto DELETEBACKUPFAILED
echo %DATE%_%TIME%: Deleted DB Backup !backupFileName! from RDS successfully



rem ARCHIVE COMPRESSED FILE
set operationName="Archive Portal Database backup zips"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

echo %DATE%_%TIME%: Archiving !rarFileName! in S3 ...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h -1 -Q "DECLARE @Result int; EXEC @Result = xp_cmdshell '!AWS_EXE_WITH_PATH! s3 cp  !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!  !CXC_DB_S3_BUCKET!/!tgtRarFileName!',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 3, @Result); " 
if errorlevel 1 goto ARCHIVEFAILED
echo %DATE%_%TIME%: Archived Compressed File successfully
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Portal DBBackup Zip Archived" -m "Archived Portal DB backup zip file !tgtRarFileName!" !CXC_SMTP_CONN_STRING!
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul


rem DELETE COMPRESSED FILE
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h -1 -Q "SET NOCOUNT ON; DECLARE @Result int; EXEC @Result = xp_cmdshell 'del !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 4, @Result); " 
if errorlevel 1 goto DELETECOMPRESSEDFAILED
echo %DATE%_%TIME%: Deleted Compressed File !rarFileName! from RDS successfully





echo %DATE%_%TIME%: Backup_Compress_Archive worflow Completed
goto SCRIPTEND


:BACKUPFAILED
set errorCode=%ERRORLEVEL%
echo %DATE%_%TIME%: Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%: "DB backup failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Portal Database Backup Failed" -m "Unable to backup Portal database %CXCDBFORPORTAL%" !CXC_SMTP_CONN_STRING!
goto DATAEXTRACTERROR


:COMPRESSFAILED
set errorCode=%ERRORLEVEL%
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Compress failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to zip Portal DBBackup" -m "Unable to zip Portal DB backup file" !CXC_SMTP_CONN_STRING!
goto DATAEXTRACTERROR


:DELETEBACKUPFAILED
set errorCode=%ERRORLEVEL%
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%: "Delete DB backup failed"
goto DATAEXTRACTERROR


:ARCHIVEFAILED
set errorCode=%ERRORLEVEL%
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Archive failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to archive Portal DBBackup Zip" -m "Unable to archive Portal DB backup zip file" !CXC_SMTP_CONN_STRING!
goto DATAEXTRACTERROR


:DELETECOMPRESSEDFAILED
set errorCode=%ERRORLEVEL%
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Delete Compressed File failed"
goto DATAEXTRACTERROR

:DATAEXTRACTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i DataExtract_Insert_OperationState.sql > nul
exit /b %errorCode%

:SCRIPTEND
exit /b 0
