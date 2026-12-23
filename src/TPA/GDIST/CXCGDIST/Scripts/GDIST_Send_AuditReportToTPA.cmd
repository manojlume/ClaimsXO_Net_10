@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call GDIST_SetEnv.cmd

set /a "errorCode=0"

set operationName="Send Audit Reports to TPA"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i GDIST_Insert_OperationState.sql > nul

call GDIST_Set_TPAEmailAddress_In_StateParams.cmd
CXCEngine.exe GDIST_ClaimsAudit GDIST_ClaimsAudit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul

CXCEngine.exe GDIST_TransactionsAudit GDIST_TransactionsAudit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i GDIST_Insert_OperationState.sql > nul

goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR

:TPAERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i GDIST_Insert_OperationState.sql > nul
goto TPAEND	

:TPAEND
