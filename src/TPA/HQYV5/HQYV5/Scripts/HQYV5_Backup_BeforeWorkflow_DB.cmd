@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5_SetEnv.cmd

set /a "errorCode=0"

set operationName="Delete existing before-workflow backups"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

set rarFileName=%CXCDB%_BeforeMatch_*.rar
set rarFileNameWithPath=!CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName! 

rem delete any old before workflow backups
del /f !rarFileNameWithPath!
echo old backup zips deleted

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul



set operationName="Backup Database before workflow"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)
for /f "tokens=1-2 delims=/:" %%a in ('time /t') do (set mytime=%%a%%b)

set backupFileName=%CXCDB%_BeforeMatch_%mydate%_%mytime%.bak
set backupFileNameWithPath=!CXC_DB_BACKUP_FOLDER!\!backupFileName! 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "BACKUP DATABASE %CXCDB% TO DISK = '!backupFileNameWithPath!'"
if errorlevel 1 goto DBBACKUPFAILED

echo Backed up DB %CXCDB% before workflow
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Backed up DB before workflow" -m "Backed up DB %CXCDB% before workflow" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND


:DBBACKUPFAILED
set errorCode=%ERRORLEVEL%
echo  Unable to backup %CXCDB% Database before workflow
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to backup before workflow Database" -m "Unable to backup Database before workflow" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND	

:TPAEND
