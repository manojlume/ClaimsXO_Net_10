@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd


call PayFlex_Set_PayFlexEmailAddress_In_StateParams.cmd
CXCEngine.exe PayFlexClaims_RAudit PayFlexClaims_RAudit
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul
goto PAYFLEXEND


:PAYFLEXEND
