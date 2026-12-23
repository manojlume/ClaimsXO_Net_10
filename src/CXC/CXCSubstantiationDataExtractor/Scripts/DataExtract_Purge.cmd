@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call DataExtract_SetEnv.cmd

sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "delete from WorkflowIdsInProgress" -h -1 



echo Beginning DB Purge...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Portal DB Purge" -m "Beginning Portal DB Purge" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 


echo Insert into WorkflowIdsInProgress...
set operationName="Insert SubstantiatedTransationsData into WorkflowIdsInProgress"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i DataExtract_Purge_Insert_SubstantiatedTransactionsData_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Insert TransactionsData into WorkflowIdsInProgress"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i DataExtract_Purge_Insert_TransactionsData_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Insert Consolidated Claims from ClaimsData into WorkflowIdsInProgress"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i DataExtract_Purge_Insert_ConsolidatedClaims_ClaimsData_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Insert Flagged Claims from ClaimsData into WorkflowIdsInProgress"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i DataExtract_Purge_Insert_FlaggedClaims_ClaimsData_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%





echo Delete from Tables...
set operationName="Delete from SubstantiatedTransactionsData"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -i DataExtract_Purge_Delete_SubstantiatedTransactionsData.sql
if errorlevel 1 goto DELETEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Delete from TransactionsData"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -i DataExtract_Purge_Delete_TransactionsData.sql
if errorlevel 1 goto DELETEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Delete from ConsolidatedClaims"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul
set /a counter=0

:DELETECCAGAIN
del /f !tempFileNameWithPath!
sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM ClaimsData where Id in (SELECT Id from WorkflowIdsInProgress where SourceTable = 'CC_ClaimsData')" -h -1 > !tempFileNameWithPath!
set /p x=< !tempFileNameWithPath!
echo Number of Consolidated Claims in ClaimsData remaining: !x!

if !x! gtr 0 (
	
	set /a counter=counter+1
	echo Deleting Consolidated Claims from ClaimsData Round !counter!
	
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v BatchSize=%CXC_PURGE_BATCH_SIZE% -b -i DataExtract_Purge_Delete_ConsolidatedClaims_ClaimsData.sql
	if errorlevel 1 goto DELETEERROR
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 
	
	echo %DATE%_%TIME%: Deleted Consolidated Claims from ClaimsData for Round !counter!
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Deleted Consolidated Claims from ClaimsData for Round !counter!" -m "Deleted Consolidated Claims from ClaimsData for Round !counter!" !CXC_SMTP_CONN_STRING!


	goto DELETECCAGAIN
)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Deleted all Consolidated Claims from ClaimsData" -m "Deleted all Consolidated Claims from ClaimsData" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Delete FlaggedClaims"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i DataExtract_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -i DataExtract_Purge_Delete_FlaggedClaims_ClaimsData.sql
if errorlevel 1 goto DELETEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDBFORPORTAL% -i DataExtract_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i DataExtract_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




if "%CXC_PURGE_DATA%"=="true" (
	echo DB Backup After Purge...
	call DataExtract_BackupZipArchiveDB.cmd
)


echo Purge complete...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Purge complete" -m "Purge complete" !CXC_SMTP_CONN_STRING!


goto DATAEXTRACTEND


:INSERTERROR
set errorCode=%ERRORLEVEL%
echo  There was an error inserting into WorkflowIdsInProgress
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error inserting into WorkflowIdsInProgress" -m "Error inserting into WorkflowIdsInProgress" !CXC_SMTP_CONN_STRING!
goto DATAEXTRACTERROR


:DELETEERROR
set errorCode=%ERRORLEVEL%
echo  There was an error while deleting
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error while deleting" -m "Error while deleting" !CXC_SMTP_CONN_STRING!
goto DATAEXTRACTERROR


:DATAEXTRACTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPAID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i DataExtract_Insert_OperationState.sql > nul
goto DATAEXTRACTEND	

:DATAEXTRACTEND
