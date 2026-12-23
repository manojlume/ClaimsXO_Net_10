@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexExtract_SetEnv.cmd


echo Beginning DB Extract...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning DB Extract" -m "Beginning DB Extract" !CXC_SMTP_CONN_STRING!


set operationName="Data Extract"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlexExtract_Insert_OperationState.sql > nul

XoDataImportProgram PayFlex

rem this is temp - for now we can manually control creating indexes without running through the program again. If set to false in App.config, uncomment this.
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i TargetDB_CreateIndexes.sql   > nul 


sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% LogicalLogFileName=%CXCDBFORPORTAL_LOGICAL_LOGFILENAME% -i PayFlexExtract_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlexExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%


