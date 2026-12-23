@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexExtract_SetEnv.cmd

set /a "errorCode=0"

set operationName="Zip Portal Database backups"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlexExtract_Insert_OperationState.sql > nul

set backupFileNames=*.bak
set backupFileNamesWithPath=!CXC_DB_BACKUP_FOLDER!\!backupFileNames! 

for %%i in (!backupFileNamesWithPath!) do (
	set rarFileName="%%~ni".rar
	set rarFileNameWithPath=!CXC_DB_BACKUP_ZIP_FOLDER!\!rarFileName!
	echo Started zipping database backup "%%i"...
	!CXC_RAR_EXE_WITH_PATH! a -m2 !rarFileNameWithPath! "%%i"
	if errorlevel 1 goto ZIPFAILED
	echo Zipped Database backup "%%i"
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Zipped Portal Database backup" -m "Zipped Portal Database backup %%i" !CXC_SMTP_CONN_STRING!	
	del /f "%%i"
	echo Deleted Database backup "%%i"
	
)

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlexExtract_Insert_OperationState.sql > nul

goto PAYFLEXEND



:ZIPFAILED
set errorCode=%ERRORLEVEL%
echo DBBackup Zip Failed
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to zip DBBackup" -m "Unable to zip DB backup file" !CXC_SMTP_CONN_STRING!
goto PAYFLEXERROR


:PAYFLEXERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlexExtract_Insert_OperationState.sql > nul
goto PAYFLEXEND	


:PAYFLEXEND
 