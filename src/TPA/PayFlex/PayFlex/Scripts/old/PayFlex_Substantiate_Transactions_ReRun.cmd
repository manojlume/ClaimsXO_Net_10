@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd


set tempFileNameWithPath=!CXC_TEMP_FOLDER!\SQLResult.txt
 
call PayFlex_Set_NoResetTransactions_In_StateParams.cmd


sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SELECT COUNT(1) FROM FLAG"
if errorlevel 1 goto DBCONNECTIONFAILED
echo Able to connect to DB %CXCDB%

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

set x=1
:WHILE1
	echo Number of TOBESUBSTANTIATED transactions: !x!
    if !x! gtr 0 (
       
		echo "Running Match Again..." 
		CXCEngine.exe PayFlex_ClaimMatch PayFlex_ClaimMatch > nul
		sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul
		
		del /f !tempFileNameWithPath!
		sqlcmd !CXC_SQL_CMD_CONN_STRING!  -Q "SET NOCOUNT ON; SELECT COUNT(1) FROM DebitCardTransaction where Status='TOBESUBSTANTIATED'" -h -1 > !tempFileNameWithPath!
		set /p x=< !tempFileNameWithPath!
				
        goto WHILE1
    )


CXCEngine.exe PayFlex_Substantiated_TransactionsGen PayFlex_Substantiated_TransactionsGen
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe PayFlex_MetricUpdate PayFlex_MetricUpdate
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexTransactions_Audit PayFlexTransactions_Audit
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Backup_AfterMatch_DB.cmd
	echo Backed up PayFlex DB %CXCDB% after Match
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Backed up PayFlex DB after Match" -m "Backed up PayFlex DB %CXCDB% after Match" !CXC_SMTP_CONN_STRING!
)
goto PAYFLEXEND





:DBCONNECTIONFAILED
echo  Error connecting to DB %CXCDB%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to connect to Database" -m "Error connecting to DB %CXCDB%" !CXC_SMTP_CONN_STRING!
goto PAYFLEXEND


:PAYFLEXEND
