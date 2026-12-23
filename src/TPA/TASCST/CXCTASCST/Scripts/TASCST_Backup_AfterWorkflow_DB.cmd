@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call TASCST_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning AfterWokflow DB backup" -m "Beginning AfterWokflow DB backup" !CXC_SMTP_CONN_STRING!

set operationName="Backup Database after workflow"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i TASCST_Insert_OperationState.sql > nul


echo !CXC_DB_BACKUP_FOLDER!
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

echo Backing up database...

for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)
for /f "tokens=1-3 delims=: " %%a in ('time /t') do (set mytime=%%a%%b%%c)
set backupFileName=%CXCDB%_%mydate%_%mytime%.bak
echo %DATE%_%TIME%: Backing up Database !CXCDB! as !backupFileName! in RDS ...
echo BACKUP DATABASE !CXCDB! TO DISK = N'!CXC_DB_BACKUP_FOLDER!\!backupFileName!
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -h-1 -Q "BACKUP DATABASE !CXCDB! TO DISK = N'!CXC_DB_BACKUP_FOLDER!\!backupFileName!' WITH INIT, COMPRESSION, STATS=10" 
if errorlevel 1 goto BACKUPFAILED
echo %DATE%_%TIME%: Backed up After Match DB successfully
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Backed up TASCST DB after workflow" -m "Backed up TASCST DB %CXCDB% after workflow" !CXC_SMTP_CONN_STRING!



sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i TASCST_Insert_OperationState.sql > nul
goto SCRIPTEND




:BACKUPFAILED
echo %DATE%_%TIME%: Errorlevel  %ERRORLEVEL%
echo %DATE%_%TIME%: "Unable to backup %CXCDB% Database before workflow"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to backup before workflow Database" -m "Unable to backup Database before workflow" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i TASCST_Insert_OperationState.sql > nul
goto SCRIPTEND	


:SCRIPTEND
