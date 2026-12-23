@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQY_SetEnv.cmd

set /a "errorCode=0"

set operationName="Insert and Process Transactions"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

set tempFileNameWithPath=!CXC_TEMP_FOLDER!\SQLResult.txt

echo Beginning Transactions Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Transactions Processing" -m "Beginning Transactions Processing" !CXC_SMTP_CONN_STRING!
 
CXCEngine.exe HQY_TransactionIns HQY_TransactionIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_DeleteOldTransactions.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul  

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_Reset_Transactions.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_CheckDuplicateTransaction HQY_CheckDuplicateTransaction 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_TransactionProc HQY_TransactionProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul



set operationName="Insert & Process TPA Finalized Txns"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

CXCEngine.exe HQY_TPAFinalized_TransactionIns HQY_TPAFinalized_TransactionIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_Reset_FinalizedTransactions.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_TPAFinalizedTxnProc HQY_TPAFinalizedTxnProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_TPAFinalizedTxnRev HQY_TPAFinalizedTxnRev > nul
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQY_Set_ResetTransactions_In_StateParams.cmd
)



set operationName="Match Claims with Transactions"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

echo Beginning Matching...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Matching" -m "Beginning Matching" !CXC_SMTP_CONN_STRING!
CXCEngine.exe HQY_ClaimMatch HQY_ClaimMatch  > nul 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul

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

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_MoveZeroAmtSubstantiatedTransactionsToSTZeroAmtTable.sql


set operationName="Generate CXC Substantiation File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

CXCEngine.exe HQY_Substantiated_TransactionsGen HQY_Substantiated_TransactionsGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul



CXCEngine.exe HQY_MetricUpdate HQY_MetricUpdate
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul


if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQY_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe HQYTransactions_Audit HQYTransactions_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

 
if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQY_Backup_AfterWorkflow_DB.cmd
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
		call HQY_Set_NoResetTransactions_In_StateParams.cmd
	)
 
	CXCEngine.exe HQY_ClaimMatch HQY_ClaimMatch > nul
	if errorlevel 1 goto ENGINEERROR
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul
	
	echo Completed Matching for Round !counter!
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Completed Matching for Round !counter!" -m "Completed Matching for Round !counter!" !CXC_SMTP_CONN_STRING!

	goto MATCHAGAIN
)

echo Completed Matching
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Completed Matching" -m "Completed Matching" !CXC_SMTP_CONN_STRING!
	
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul

goto AFTERMATCH


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR

:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQY_Insert_OperationState.sql > nul
goto TPAEND	

:TPAEND
