@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Zip DB backup" -m "Beginning Zip DB backup" !CXC_SMTP_CONN_STRING!

set operationName="Zip Database backups"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

set backupFileNames=*.bak
set backupFileNamesWithPath=!CXC_DB_BACKUP_FOLDER!\!backupFileNames! 

for %%i in (!backupFileNamesWithPath!) do (
	set rarFileName="%%~ni".rar
	set rarFileNameWithPath=!CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!
	echo Started zipping database backup "%%i"...
	!CXC_RAR_EXE_WITH_PATH! a -m2 !rarFileNameWithPath! "%%i"
	if errorlevel 1 goto ZIPFAILED
	echo Zipped Database backup "%%i"
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Zipped Database backup" -m "Zipped Database backup %%i" !CXC_SMTP_CONN_STRING!	
	del /f "%%i"
	echo Deleted Database backup "%%i"
	
)

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND



:ZIPFAILED
set errorCode=%ERRORLEVEL%
echo DBBackup Zip Failed
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to zip DBBackup" -m "Unable to zip DB backup file" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND	


:TPAEND
 