@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd



echo Beginning Claims Re-Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Claims Re-Processing" -m "Beginning Claims Re-Processing" !CXC_SMTP_CONN_STRING!

 
CXCEngine.exe PayFlex_GroupMapIns PayFlex_GroupMapIns

CXCEngine.exe PayFlex_EligibilityFilterIns PayFlex_EligibilityFilterIns
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_ReverseGroupMap_Eligibility.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   

rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i   PayFlex_Update_Group_to_EIN_In_ConsolidatedClaims.sql
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i   PayFlex_Update_EIN_In_Claims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -i   PayFlex_Reset_ConsolidatedClaims.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   

CXCEngine.exe PayFlex_ConsolidatedClaimProc PayFlex_ConsolidatedClaimProc
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   


CXCEngine.exe PayFlex_RManualEmployeeGen PayFlex_RManualEmployeeGen
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   

if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe PayFlexClaims_RAudit PayFlexClaims_RAudit
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   
goto PAYFLEXEND


:PAYFLEXEND

 
