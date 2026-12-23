@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQY_SetEnv.cmd

set /a "errorCode=0"

if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQY_Set_HQYEmailAddress_In_StateParams.cmd
)

echo Beginning Claims Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Claims Processing" -m "Beginning Claims Processing" !CXC_SMTP_CONN_STRING!


set operationName="Insert and Process Eligiblity"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

CXCEngine.exe HQY_ChannelSpecificFilterIns HQY_ChannelSpecificFilterIns
if errorlevel 1 goto ENGINEERROR 

CXCEngine.exe HQY_EligibilityFilterIns HQY_EligibilityFilterIns
if errorlevel 1 goto ENGINEERROR  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 
 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_DeleteOldPlans.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_Update_ChannelSpecific_Employers.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul



set operationName="Reset XX Claims & Transactions"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

CXCEngine.exe HQY_XXReset HQY_XXReset
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul
 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul


set operationName="Insert And Process Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul
 
CXCEngine.exe HQY_ClaimIns HQY_ClaimIns 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_DeleteOldClaims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_CheckDuplicateClaim HQY_CheckDuplicateClaim 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_ClaimProc HQY_ClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_ClaimAgg HQY_ClaimAgg
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

	
CXCEngine.exe HQY_Consolidated_ClaimIns HQY_Consolidated_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_Reset_ConsolidatedClaims.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_ConsolidatedClaimProc HQY_ConsolidatedClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul



set operationName="Insert & Process TPA Finalized Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

CXCEngine.exe HQY_TPA_Finalized_ClaimIns HQY_TPA_Finalized_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i HQY_Reset_FinalizedClaims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_TPAFinalizedClaimProc HQY_TPAFinalizedClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

CXCEngine.exe HQY_TPAFinalizedClaimRev HQY_TPAFinalizedClaimRev > nul
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul



set operationName="Generate Manual Claim File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul

CXCEngine.exe HQY_ManualEmployeeGen HQY_ManualEmployeeGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call HQY_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe HQYClaims_Audit HQYClaims_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i HQY_UpdateStats.sql   > nul 


 
call HQY_Substantiate_Transactions.cmd 
goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQY_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
