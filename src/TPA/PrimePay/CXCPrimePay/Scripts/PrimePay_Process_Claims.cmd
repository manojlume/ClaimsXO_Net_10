@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  

set /a "errorCode=0"

set operationName="Insert Eligiblity"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_EligibilityFilterIns PrimePay_EligibilityFilterIns 
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PrimePay_Substantiation_FilterIns PrimePay_Substantiation_FilterIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PrimePay_EmployerRuleIns PrimePay_EmployerRuleIns
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Insert Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePayConnectiCare_ClaimIns PrimePayConnectiCare_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - CTCare" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe PrimePayConnectiCareUBH_ClaimIns PrimePayConnectiCareUBH_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - UBH" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe PrimePayOxford_ClaimIns PrimePayOxford_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - Oxford" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)
 
CXCEngine.exe HighMarkPharma_ClaimIns HighMarkPharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - HighMarkPharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HighMarkMedical_ClaimIns HighMarkMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - HighMarkMedical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe PrimePayFacetsCtCare_ClaimIns PrimePayFacetsCtCare_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - FacetsCTCare" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)
 

rem CXCEngine.exe PrimePayCoxHealth_MedicalClaimIns PrimePayCoxHealth_MedicalClaimIns
rem if errorlevel 1 (
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - CoxHealth" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
rem )

rem CXCEngine.exe PrimePayExcellusMedical_ClaimIns PrimePayExcellusMedical_ClaimIns
rem if errorlevel 1 (
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName="Insert Claims Failed - Excellus Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
rem )

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Generate ALG Provider Import File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_ProviderGen PrimePay_ProviderGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Process Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_ClaimProc PrimePay_ClaimProc
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PrimePay_ClaimAgg PrimePay_ClaimAgg
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PrimePay_ClaimPostAgg PrimePay_ClaimPostAgg
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Generate ALG Claim Import File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_ClaimGen PrimePay_ClaimGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Generate Manual Claim File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_ManualClaimGen PrimePay_ManualClaimGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PrimePayFTP_Push_Files.cmd
	echo Pushed output files to PrimePay FTP server
)


set operationName="Update Metric Table"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_MetricUpdate PrimePay_MetricUpdate
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


set operationName="Send Audit Report to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe PrimePay_Audit PrimePay_Audit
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
