@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call Clarity_SetEnv.cmd

set /a "errorCode=0"

set operationName="Send Audit Reports to TPA"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Clarity_Insert_OperationState.sql > nul

call Clarity_Set_ClarityEmailAddress_In_StateParams.cmd
CXCEngine.exe ClarityClaims_Audit ClarityClaims_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul

CXCEngine.exe ClarityTransactions_Audit ClarityTransactions_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i Clarity_UpdateStats.sql   > nul

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Clarity_Insert_OperationState.sql > nul

goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR

:TPAERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i Clarity_Insert_OperationState.sql > nul
goto TPAEND	

:TPAEND
