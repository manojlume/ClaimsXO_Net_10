@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5_SetEnv.cmd

set /a "errorCode=0"

if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQYV5_Set_HQYV5EmailAddress_In_StateParams.cmd
)

echo Beginning Claims Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Claims Processing" -m "Beginning Claims Processing" !CXC_SMTP_CONN_STRING!


set operationName="Insert and Process Eligiblity"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

CXCEngine.exe HQYV5_ChannelSpecificFilterIns HQYV5_ChannelSpecificFilterIns
if errorlevel 1 goto ENGINEERROR 

CXCEngine.exe HQYV5_EligibilityFilterIns HQYV5_EligibilityFilterIns
if errorlevel 1 goto ENGINEERROR  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 
 
CXCEngine.exe HQYV5_EligibilityFilterProc HQYV5_EligibilityFilterProc
if errorlevel 1 goto ENGINEERROR  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 
 
 
 
rem -------- delete obselete / duplicate CXC generated coverage records --------
echo Running SQL: HQYV5_DeleteCovWithNon0315ModifiedTermDateAmongCURRENT.sql   
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_DeleteCovWithNon0315ModifiedTermDateAmongCURRENT.sql   
if errorlevel 1 goto ENGINEERROR

echo Running SQL: HQYV5_DeleteCovWith0315ModifiedTermDateAmongCURRENT.sql  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_DeleteCovWith0315ModifiedTermDateAmongCURRENT.sql   
if errorlevel 1 goto ENGINEERROR

echo Running SQL: HQYV5_DeleteCovModifiedTermDateAmongPRIORAndCURRENT.sql  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_DeleteCovModifiedTermDateAmongPRIORAndCURRENT.sql   
if errorlevel 1 goto ENGINEERROR

echo Running SQL: HQYV5_DeleteCovModifiedTermDateAmongPRIOR.sql  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_DeleteCovModifiedTermDateAmongPRIOR.sql   
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul
 
 
 
 
 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQYV5_DeleteOldPlans.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQYV5_Update_ChannelSpecific_Employers.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul



set operationName="Reset XX Claims & Transactions"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

CXCEngine.exe HQYV5_XXReset HQYV5_XXReset
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul
 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul


set operationName="Insert And Process Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul
 
CXCEngine.exe HQYV5_ClaimIns HQYV5_ClaimIns 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQYV5_DeleteOldClaims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

CXCEngine.exe HQYV5_CheckDuplicateClaim HQYV5_CheckDuplicateClaim 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

CXCEngine.exe HQYV5_ClaimProc HQYV5_ClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

CXCEngine.exe HQYV5_ClaimAgg HQYV5_ClaimAgg
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

	
CXCEngine.exe HQYV5_Consolidated_ClaimIns HQYV5_Consolidated_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQYV5_Reset_ConsolidatedClaims.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

CXCEngine.exe HQYV5_ConsolidatedClaimProc HQYV5_ConsolidatedClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul



set operationName="Insert & Process TPA Finalized Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

CXCEngine.exe HQYV5_TPA_Finalized_ClaimIns HQYV5_TPA_Finalized_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQYV5_Reset_FinalizedClaims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

CXCEngine.exe HQYV5_TPAFinalizedClaimProc HQYV5_TPAFinalizedClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

CXCEngine.exe HQYV5_TPAFinalizedClaimRev HQYV5_TPAFinalizedClaimRev > nul
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul



set operationName="Generate Manual Claim File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

CXCEngine.exe HQYV5_ManualEmployeeGen HQYV5_ManualEmployeeGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQYV5_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe HQYV5Claims_Audit HQYV5Claims_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQYV5_UpdateStats.sql   > nul 


 
call HQYV5_Substantiate_Transactions.cmd 
goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
