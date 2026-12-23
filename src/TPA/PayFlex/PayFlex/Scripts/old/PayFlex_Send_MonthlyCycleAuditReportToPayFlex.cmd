@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd

set /a "errorCode=0"

set operationName="Send Audit Report to TPA"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

call PayFlex_Set_PayFlexEmailAddress_In_StateParams.cmd

CXCEngine.exe PayFlexTransactions_Audit PayFlexTransactions_Audit
if errorlevel 1 goto PAYFLEXERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul

goto PAYFLEXEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto PAYFLEXERROR

:PAYFLEXERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto PAYFLEXEND	


:PAYFLEXEND
