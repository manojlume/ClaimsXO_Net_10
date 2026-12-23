@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd

set /a "errorCode=0"

set operationName="Restore Portal Database"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul


for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)
set sourceBackupFileName=%CXCDB%_%mydate%.bak
set sourceBackupFileNameWithPath=!CXC_DB_BACKUP_FOLDER!\!sourceBackupFileName! 
set targetDbName=!CXCDBFORPORTAL!

rem Make sure the folder !CXC_DB_DATA_FOLDER!\!CXCDBFORPORTAL!\ exists
set mdfFileNameWithPathOfTargetDb=!CXC_DB_DATA_FOLDER!\!CXCDBFORPORTAL!\!CXCDBFORPORTAL!.mdf
set ldfFileNameWithPathOfTargetDb=!CXC_DB_DATA_FOLDER!\!CXCDBFORPORTAL!\!CXCDBFORPORTAL!_log.ldf

rem In production, the logical names of mdf and ldf files of the source database is inconsistent with the source database name, hence the next 2 lines of code. Otherwise set them to CXCDB
set logicalNameOfSourceDbData=!CXCDBFORPORTAL!
set logicalNameOfSourceDbLog=!CXCDBFORPORTAL!_log


if not exist !sourceBackupFileNameWithPath! goto NOBACKUP


echo Copying User Info from %CXCDBFORPORTAL% to %CXCDB% before restore...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v FROMDB=%CXCDBFORPORTAL% -i PayFlex_Copy_UserInfo.sql > nul

echo Copying Operation State Info from %CXCDBFORPORTAL% to %CXCDB% before restore...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v FROMDB=%CXCDBFORPORTAL% -i PayFlex_Copy_OperationStateInfo.sql > nul


echo Restoring database from %CXCDB% to %CXCDBFORPORTAL%...
sqlcmd -E -b -S %CXCHOST%  -Q "ALTER DATABASE !targetDbName! SET OFFLINE WITH ROLLBACK IMMEDIATE"
sqlcmd -E -b -S %CXCHOST%  -Q "RESTORE DATABASE !targetDbName! FROM DISK = '!sourceBackupFileNameWithPath!' WITH MOVE '!logicalNameOfSourceDbData!' TO '!mdfFileNameWithPathOfTargetDb!', MOVE '!logicalNameOfSourceDbLog!' TO '!ldfFileNameWithPathOfTargetDb!', NORECOVERY, REPLACE"
sqlcmd -E -b -S %CXCHOST%  -Q "RESTORE DATABASE !targetDbName! WITH RECOVERY"
if errorlevel 1 goto DBRESTOREFAILED
echo  Restored %CXCDBFORPORTAL% DB from %CXCDB%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Restored Database" -m "Restored %CXCDBFORPORTAL% DB from %CXCDB%" !CXC_SMTP_CONN_STRING!

echo Copying User Info from %CXCDB% to %CXCDBFORPORTAL% after restore...
sqlcmd -E -S %CXCHOST% -d %CXCDBFORPORTAL% -v FROMDB=%CXCDB% -i PayFlex_Copy_UserInfo.sql > nul

echo Copying Operation State Info from %CXCDB% to %CXCDBFORPORTAL% after restore...
sqlcmd -E -S %CXCHOST% -d %CXCDBFORPORTAL% -v FROMDB=%CXCDB% -i PayFlex_Copy_OperationStateInfo.sql > nul


sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul

goto PAYFLEXEND


:NOBACKUP
set errorCode=%ERRORLEVEL%
echo No Backup to Restore From
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - No Backup to Restore From" -m "No Backup to restore from" !CXC_SMTP_CONN_STRING!
goto PAYFLEXERROR


:DBRESTOREFAILED
set errorCode=%ERRORLEVEL%
echo  Error restoring %CXCDBFORPORTAL% DB from %CXCDB%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to restore Database" -m "Error restoring %CXCDBFORPORTAL% DB from %CXCDB%" !CXC_SMTP_CONN_STRING!
goto PAYFLEXERROR


:PAYFLEXERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto PAYFLEXEND	


:PAYFLEXEND
 