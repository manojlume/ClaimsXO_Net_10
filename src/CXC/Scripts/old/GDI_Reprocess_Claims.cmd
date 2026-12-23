Call SetEnv.cmd

SETLOCAL ENABLEDELAYEDEXPANSION

set OPERATION_NAME="Reprocess - Insert Eligiblity"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

CXCEngine.exe GDI_ClientIns GDI_ClientIns
if errorlevel 1 goto GDIERROR

CXCEngine.exe GDI_EligibilityFilterIns GDI_EligibilityFilterIns
if errorlevel 1 goto GDIERROR

CXCEngine.exe GDI_NonParticipantFilterIns GDI_NonParticipantFilterIns
if errorlevel 1 goto GDIERROR

CXCEngine.exe GDI_ResetFilterIns GDI_ResetFilterIns
if errorlevel 1 goto GDIERROR

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



set OPERATION_NAME="Reprocess - Reset Claims"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_Processed_For_GDI_Claims.sql

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i UpdateStats.sql 
CXCEngine.exe GDI_PrepareForClaimReProc GDI_PrepareForClaimReProc
if errorlevel 1 goto GDIERROR

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



set OPERATION_NAME="Reprocess - Process Claims"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i UpdateStats.sql 
CXCEngine GDI_ClaimProc GDI_ClaimProc
if errorlevel 1 goto GDIERROR

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CancelMatchingClaimsWithDifferentClaimNumbers.sql

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i UpdateStats.sql 
CXCEngine GDI_ClaimAgg GDI_ClaimAgg
if errorlevel 1 goto GDIERROR
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



set OPERATION_NAME="Reprocess - Generate LH1 Claim Files"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

CXCEngine GDI_RClaimGen GDI_RClaimGen
if errorlevel 1 goto GDIERROR
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul


set OPERATION_NAME="Reprocess - Generate Manual Claim File"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

rem CXCEngine GDI_RManualClaimGen GDI_RManualClaimGen
CXCEngine.exe GDI_RManualPatientGen GDI_RManualPatientGen
if errorlevel 1 goto GDIERROR

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



rem set OPERATION_NAME="Reprocess - Generate  Aggregate Report"
rem sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul
rem 
rem CXCEngine GDI_RAggReportGen GDI_RAggReportGen
rem if errorlevel 1 goto GDIERROR
rem 
rem sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



set OPERATION_NAME="Reprocess - Send Audit Report to TPA"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

CXCEngine GDI_RAudit GDI_RAudit
if errorlevel 1 goto GDIERROR

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



rem set OPERATION_NAME="Reprocess - Populate New Providers"
rem sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul
rem 
rem CXCEngine.exe GDI_NewProviderPopulate GDI_NewProviderPopulate
rem if errorlevel 1 goto GDIERROR
rem 
rem sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul

goto GDIEND


:GDIERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i Insert_OperationState.sql > nul
goto GDIEND


:GDIEND
