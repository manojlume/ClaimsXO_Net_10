@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd

set /a "errorCode=0"

set operationName="Insert and Process Transactions"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

set tempFileNameWithPath=!CXC_TEMP_FOLDER!\SQLResult.txt

echo Beginning Transactions Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Transactions Processing" -m "Beginning Transactions Processing" !CXC_SMTP_CONN_STRING!

 
rem CXCEngine.exe PayFlex_EligibilityFilterIns PayFlex_EligibilityFilterIns
 
CXCEngine.exe PayFlex_TransactionIns PayFlex_TransactionIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_DeleteOldTransactions.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul  

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_ReverseGroupMap_Transactions.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 


sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_Reset_Transactions.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlex_CheckDuplicateTransaction PayFlex_CheckDuplicateTransaction 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlex_TransactionProc PayFlex_TransactionProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

CXCEngine.exe PayFlex_SubstantiationProc PayFlex_SubstantiationProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Backup_BeforeWorkflow_DB.cmd
)


if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Set_ResetTransactions_In_StateParams.cmd
)



set operationName="Match Claims with Transactions"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul


echo Beginning Matching...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Matching" -m "Beginning Matching" !CXC_SMTP_CONN_STRING!
CXCEngine.exe PayFlex_ClaimMatch PayFlex_ClaimMatch > nul
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul
if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	echo Completed Matching for Round 1
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Completed Matching for Round 1" -m "Completed Matching for Round 1" !CXC_SMTP_CONN_STRING!
) else (
	echo Completed Matching
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Completed Matching" -m "Completed Matching" !CXC_SMTP_CONN_STRING!

)
	



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	
	set x=1
	set /a counter=1
	goto MATCHAGAIN
)	


:AFTERMATCH

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_MoveZeroAmtSubstantiatedTransactionsToSTZeroAmtTable.sql

set operationName="Generate CXC Substantiation File"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

CXCEngine.exe PayFlex_Substantiated_TransactionsGen PayFlex_Substantiated_TransactionsGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul



CXCEngine.exe PayFlex_MetricUpdate PayFlex_MetricUpdate
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul


if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe PayFlexTransactions_Audit PayFlexTransactions_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

 
if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Zip_DBBackup.cmd
	call PayFlex_Backup_AfterWorkflow_DB.cmd
)
goto TPAEND



:MATCHAGAIN
for /f %%a in ('sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT COUNT(1) FROM DebitCardTransaction where Status='TOBESUBSTANTIATED'"') do set x=%%a

echo Number of TOBESUBSTANTIATED transactions: !x!
sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT 'Number of participants with TOBESUBSTANTIATED transactions: ', COUNT(distinct ParticipantSSN) FROM DebitCardTransaction where Status='TOBESUBSTANTIATED'" -h -1
	
if !x! gtr 0 (
	set /a counter=counter+1
	
	echo Begin Matching for Round !counter!
	if !counter! equ 2 ( 
		call PayFlex_Set_NoResetTransactions_In_StateParams.cmd
	)
 
	CXCEngine.exe PayFlex_ClaimMatch PayFlex_ClaimMatch > nul
	if errorlevel 1 goto ENGINEERROR
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul
	
	echo Completed Matching for Round !counter!
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Completed Matching for Round !counter!" -m "Completed Matching for Round !counter!" !CXC_SMTP_CONN_STRING!

	goto MATCHAGAIN
)

echo Completed Matching
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Completed Matching" -m "Completed Matching" !CXC_SMTP_CONN_STRING!
	
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul

goto AFTERMATCH


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR

:TPAERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND	

:TPAEND
