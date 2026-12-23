@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  

set /a "errorCode=0"

set operationName="Reprocess - Insert Eligiblity"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_EligibilityFilterIns PrimePay_EligibilityFilterIns 
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PrimePay_Substantiation_FilterIns PrimePay_Substantiation_FilterIns
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Reprocess - Reset Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PrimePay_Update_Processed_For_CtCare_UBH_NOPART_Claims.sql
 
CXCEngine.exe PrimePay_Prepare_ClaimReProc PrimePay_Prepare_ClaimReProc
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Reprocess - Process Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_ClaimProc PrimePay_ClaimProc
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PrimePay_ClaimAgg PrimePay_ClaimAgg
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PrimePay_ClaimPostAgg PrimePay_ClaimPostAgg
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Reprocess - Generate ALG Claim Import File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_RClaimGen PrimePay_RClaimGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Reprocess - Generate Manual Claim File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_RManualClaimGen PrimePay_RManualClaimGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PrimePayFTP_Push_Files.cmd
	echo Pushed output files to PrimePay FTP server
)


set operationName="Reprocess - Update Metric Table"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_MetricUpdate PrimePay_MetricUpdate
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


set operationName="Reprocess - Send Audit Report to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_RAudit PrimePay_RAudit
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto PRIMEPAYEND

:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto PRIMEPAYERROR


:PRIMEPAYERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto PRIMEPAYEND


:PRIMEPAYEND
 