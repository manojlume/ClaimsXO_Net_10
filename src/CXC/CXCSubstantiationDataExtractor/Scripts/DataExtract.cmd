@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call DataExtract_SetEnv.cmd


echo Beginning DB Extract...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning DB Extract" -m "Beginning DB Extract" !CXC_SMTP_CONN_STRING!


set operationName="Data Extract"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul


echo Deleting Old ClaimsData...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TpaId=%TPAID% YearsPrior=%CXC_DELETE_YEARS_PRIOR% -i DataExtract_DeleteOldClaimsData.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 


echo Extracting..
CXCSubstantiationDataExtractor %TPAID%
if errorlevel 1 goto DATAEXTRACTERROR

rem this is temp - for now we can manually control creating indexes without running through the program again. If set to false in App.config, uncomment this.
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i DataExtract_CreateIndexes.sql   > nul 

rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% LogicalLogFileName=%CXCDBFORPORTAL_LOGICAL_LOGFILENAME% -i DataExtract_UpdateStats.sql   > nul 

echo DB Extract Completed...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: DB Extract Completed" -m "DB Extract completed and Indexes created." !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%


goto DATAEXTRACTEND


:DATAEXTRACTERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: DB Extract Failed" -m "DB Extract failed." !CXC_SMTP_CONN_STRING!
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i DataExtract_Insert_OperationState.sql > nul
goto DATAEXTRACTEND	

:DATAEXTRACTEND
