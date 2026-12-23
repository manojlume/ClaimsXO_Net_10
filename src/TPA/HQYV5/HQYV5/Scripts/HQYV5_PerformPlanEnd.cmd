@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5_SetEnv.cmd

set /a "errorCode=0"

  
set operationName="Channel-less Match Claims with Transactions"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

set tempFileNameWithPath=!CXC_TEMP_FOLDER!\SQLResult.txt


sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SELECT COUNT(1) FROM FLAG"
if errorlevel 1 goto DBCONNECTIONFAILED
echo Able to connect to DB %CXCDB%


echo Beginning Channel-less Matching as part of PlanEnd Process...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Channel-less Matching" -m "Beginning Channel-less Matching" !CXC_SMTP_CONN_STRING!

call HQYV5_Set_ResetTransactionsForChannelLess_In_StateParams.cmd


set x=1
set /a counter=0
:WHILE2
	echo Number of TOBESUBSTANTIATED transactions: !x!
    if !x! gtr 0 (
       
	    set /a counter=counter+1
		
	    echo Begin Channel-less Matching for Round !counter!
		if !counter! equ 2 ( 
			call HQYV5_Set_NoResetTransactionsForChannelLess_In_StateParams.cmd
		)
		CXCEngine.exe HQYV5_ClaimMatch HQYV5_ClaimMatch > nul
		if errorlevel 1 goto ENGINEERROR
		sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul
		
		echo Completed Matching for Round !counter!
		%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Completed Channel-less Matching for Round !counter!" -m "Completed Channel-less Matching for Round !counter!" !CXC_SMTP_CONN_STRING!

		
		for /f %%a in ('sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT COUNT(1) FROM DebitCardTransaction where Status='TOBESUBSTANTIATED'"') do set x=%%a
		echo Number of TOBESUBSTANTIATED transactions: !x!
		sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT 'Number of participants with TOBESUBSTANTIATED transactions: ', COUNT(distinct ParticipantSSN) FROM DebitCardTransaction where Status='TOBESUBSTANTIATED'" -h -1
		
        goto WHILE2
    )

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul
	

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQYV5_MoveZeroAmtSubstantiatedTransactionsToSTZeroAmtTable.sql

set operationName="Generate CXC Substantiation File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul
	
CXCEngine.exe HQYV5_Substantiated_TransactionsGen HQYV5_Substantiated_TransactionsGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul



set operationName="Generate Employee Claim Balance File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul


rem PlanEnd Process other steps
CXCEngine HQYV5_ValidConsolidatedClaims_XOut HQYV5_ValidConsolidatedClaims_XOut	
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

CXCEngine HQYV5_ValidTransactions_XOut HQYV5_ValidTransactions_XOut
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 


rem CXCEngine HQYV5_EmployeeClaimBalance_Gen HQYV5_EmployeeClaimBalance_Gen
rem if errorlevel 1 goto ENGINEERROR
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul


CXCEngine.exe HQYV5_MetricUpdate HQYV5_MetricUpdate
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul


if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQYV5_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe HQYV5Transactions_Audit HQYV5Transactions_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQYV5_Backup_AfterWorkflow_DB.cmd
)
goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR


:DBCONNECTIONFAILED
set errorCode=%ERRORLEVEL%
echo  Error connecting to DB %CXCDB%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to connect to Database" -m "Error connecting to DB %CXCDB%" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND	


:TPAEND
