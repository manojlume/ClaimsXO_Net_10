@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd

if "%CXC_PURGE_DATA%"=="true" (
	echo DB Backup before Purge...
	call PayFlex_Backup_BeforeWorkflow_DB.cmd
)


sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "delete from PurgeTemp" -h -1 



echo Beginning DB Purge...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning DB Purge" -m "Beginning DB Purge" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 


echo Insert into PurgeTemp...
set operationName="Insert SubstantiatedTransations into PurgeTemp"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i PayFlex_Purge_Insert_SubstantiatedTransactions_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Insert DebitCardTransactions into PurgeTemp"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i PayFlex_Purge_Insert_DebitCardTransactions_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Insert ConsolidatedClaims into PurgeTemp"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i PayFlex_Purge_Insert_ConsolidatedClaims_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Insert NonFlaggedClaims into PurgeTemp"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i PayFlex_Purge_Insert_NonFlagged_Claims_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Insert FlaggedClaims into PurgeTemp"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v PurgeYear=%CXC_PURGE_YEAR% -b -i PayFlex_Purge_Insert_Flagged_Claims_Into_Temp.sql
if errorlevel 1 goto INSERTERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%





echo Delete from Tables...
set operationName="Delete from SubstantiatedTransactions"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -i PayFlex_Purge_Delete_SubstantiatedTransactions.sql
if errorlevel 1 goto DELETEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Delete from DebitcardTransactions"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -i PayFlex_Purge_Delete_DebitcardTransactions.sql
if errorlevel 1 goto DELETEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Delete from ConsolidatedClaims"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
set /a counter=0

:DELETECCAGAIN
del /f !tempFileNameWithPath!
sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM ConsolidatedClaim where Id in (SELECT Id from PurgeTemp where TableName = 'ConsolidatedClaim')" -h -1 > !tempFileNameWithPath!
set /p x=< !tempFileNameWithPath!
echo Number of Consolidated Claims remaining: !x!

if !x! gtr 0 (
	
	set /a counter=counter+1
	echo Deleting from ConsolidatedClaims Round !counter!
	
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v BatchSize=%CXC_PURGE_BATCH_SIZE% -b -i PayFlex_Purge_Delete_ConsolidatedClaims.sql
	if errorlevel 1 goto DELETEERROR
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 
	
	echo %DATE%_%TIME%: Deleted Consolidated Claims for Round !counter!
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Deleted Consolidated Claims for Round !counter!" -m "Deleted Consolidated Claims for Round !counter!" !CXC_SMTP_CONN_STRING!


	goto DELETECCAGAIN
)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Deleted all Consolidated Claims" -m "Deleted all Consolidated Claims" !CXC_SMTP_CONN_STRING!

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Delete NonFlaggedClaims"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
set /a counter=0

:DELETECLAIMAGAIN
del /f !tempFileNameWithPath!
sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM Claim where Id in (SELECT Id from PurgeTemp where TableName = 'Claim')" -h -1 > !tempFileNameWithPath!
set /p x=< !tempFileNameWithPath!
echo Number of Claims remaining: !x!

if !x! gtr 0 (
	
	set /a counter=counter+1
	echo Deleting from ConsolidatedClaims Round !counter!

	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v BatchSize=%CXC_PURGE_BATCH_SIZE% -b -i PayFlex_Purge_Delete_NonFlagged_Claims.sql
	if errorlevel 1 goto DELETEERROR
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

	echo %DATE%_%TIME%: Deleted Non Flagged Claims for Round !counter!
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Deleted Non Flagged Claims for Round !counter!" -m "Deleted Non Flagged Claims for Round !counter!" !CXC_SMTP_CONN_STRING!

	
	goto DELETECLAIMAGAIN
)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Deleted all Non Flagged Claims" -m "Deleted all Non Flagged Claims" !CXC_SMTP_CONN_STRING!

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




set operationName="Delete FlaggedClaims"
echo %DATE%_%TIME%: Started %operationName%
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -b -i PayFlex_Purge_Delete_Flagged_Claims.sql
if errorlevel 1 goto DELETEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
echo %DATE%_%TIME%: Completed %operationName%




if "%CXC_PURGE_DATA%"=="true" (
	call PayFlex_Zip_DBBackup.cmd
	call PayFlex_Backup_AfterWorkflow_DB.cmd
)


echo Purge complete...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Purge complete" -m "Purge complete" !CXC_SMTP_CONN_STRING!


goto TPAEND


:INSERTERROR
set errorCode=%ERRORLEVEL%
echo  There was an error inserting into PurgeTemp
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error inserting into Purge Temp" -m "Error inserting into Purge Temp" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:DELETEERROR
set errorCode=%ERRORLEVEL%
echo  There was an error while deleting
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error while deleting" -m "Error while deleting" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND	

:TPAEND
