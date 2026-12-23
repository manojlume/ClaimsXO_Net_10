@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call Clarity_SetEnv.cmd

set /a "errorCode=0"

if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call Clarity_Set_ClarityEmailAddress_In_StateParams.cmd
)

echo Beginning Claims Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Claims Processing" -m "Beginning Claims Processing" !CXC_SMTP_CONN_STRING!

set operationName="Insert and Process Eligiblity"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Clarity_Insert_OperationState.sql > nul

CXCEngine.exe Clarity_GroupMapIns Clarity_GroupMapIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe Clarity_EmployerIns Clarity_EmployerIns
if errorlevel 1 goto ENGINEERROR  

CXCEngine.exe Clarity_EligibilityFilterIns Clarity_EligibilityFilterIns
if errorlevel 1 goto ENGINEERROR  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i Clarity_DeleteOldPlans.sql

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i Clarity_UpdateEmployerNameInEligibility.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Clarity_Insert_OperationState.sql > nul



set operationName="Reset XX Claims & Transactions"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Clarity_Insert_OperationState.sql > nul

CXCEngine.exe Clarity_XXReset Clarity_XXReset
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul
 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Clarity_Insert_OperationState.sql > nul



set operationName="Insert And Process Claims"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Clarity_Insert_OperationState.sql > nul
 
CXCEngine.exe ClarityTPAStream_ClaimIns ClarityTPAStream_ClaimIns 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i Clarity_DeleteOldClaims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

CXCEngine.exe Clarity_ClaimProc Clarity_ClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

CXCEngine.exe Clarity_ClaimAgg Clarity_ClaimAgg
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

	
CXCEngine.exe Clarity_Consolidated_ClaimIns Clarity_Consolidated_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i Clarity_Reset_ConsolidatedClaims.sql > nul
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

CXCEngine.exe Clarity_ConsolidatedClaimProc Clarity_ConsolidatedClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Clarity_Insert_OperationState.sql > nul


CXCEngine.exe Clarity_ErrorFilesMove Clarity_ErrorFilesMove 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

set operationName="Generate Manual Claim File"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Clarity_Insert_OperationState.sql > nul

CXCEngine.exe Clarity_ManualEmployeeGen Clarity_ManualEmployeeGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Clarity_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call Clarity_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe ClarityClaims_Audit ClarityClaims_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul 


 
call Clarity_Substantiate_Transactions.cmd 
goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR


:TPAERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i Clarity_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
