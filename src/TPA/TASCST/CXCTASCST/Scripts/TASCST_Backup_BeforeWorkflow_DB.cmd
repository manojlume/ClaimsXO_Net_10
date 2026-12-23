@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call TASCST_SetEnv.cmd

set /a "errorCode=0"

set operationName="Delete existing before-workflow backups"
sqlcmd !CXC_SQL_CMD_CONN_STRING!  -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i TASCST_Insert_OperationState.sql > nul

set rarFileName=%CXCDB%_BeforeMatch_*.rar

rem delete any old before workflow backups
echo !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h-1 -Q "SET NOCOUNT ON; DECLARE @Result int; EXEC @Result = xp_cmdshell 'del /q !CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!',  no_output; IF @Result <> 0 RAISERROR('Command Failed With Result: %%d', 16, 4, @Result); " 
if errorlevel 1 goto DELETECOMPRESSEDFAILED
echo old backup zips deleted

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i TASCST_Insert_OperationState.sql > nul

set operationName="Backup Database before workflow"
sqlcmd !CXC_SQL_CMD_CONN_STRING!  -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i TASCST_Insert_OperationState.sql > nul

echo Backing up database...

for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)
for /f "tokens=1-3 delims=: " %%a in ('time /t') do (set mytime=%%a%%b%%c)
set backupFileName=%CXCDB%_BeforeMatch_%mydate%_%mytime%.bak
echo %DATE%_%TIME%:8 Backing up Database !CXCDB! as !backupFileName! in RDS ...
echo BACKUP DATABASE !CXCDB! TO DISK = N'!CXC_DB_BACKUP_FOLDER!\!backupFileName!
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h-1 -Q "BACKUP DATABASE !CXCDB! TO DISK = N'!CXC_DB_BACKUP_FOLDER!\!backupFileName!' WITH INIT, COMPRESSION, STATS=10" 
if errorlevel 1 goto BACKUPFAILED
echo %DATE%_%TIME%: Backed up DB successfully


sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i TASCST_Insert_OperationState.sql > nul

goto TPAEND



:BACKUPFAILED
echo %DATE%_%TIME%: Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%: "Unable to backup %CXCDB% Database before workflow"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to backup before workflow Database" -m "Unable to backup Database before workflow" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:COMPRESSFAILED
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Compressed File failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to compress files" -m " Unable to compress files" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:DELETECOMPRESSEDFAILED
echo %DATE%_%TIME%:  Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%:  "Delete Compressed File failed"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to delete old compressed files" -m " Unable to delete old compressed files" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i TASCST_Insert_OperationState.sql > nul
goto TPAEND	


:TPAEND
