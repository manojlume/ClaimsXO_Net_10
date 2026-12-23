rem GDI_Reprocess_ExpenseNotCov.cmd > reprocess_log.txt 2>&1
@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql   > nul

set /a "errorCode=0"

REM Set input parameters
set "TPAId=GDI"
set "CarrierId=Anthem"
set "ServiceType=H"
set "EIN=00H435"
set "FromDate=2017-01-01"
set "ToDate=2025-12-31"      

CXCEngine.exe GDI_ClientIns GDI_ClientIns
if errorlevel 1 goto ENGINEERROR


set operationName="Reprocess - Insert Eligiblity"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul



REM Store a bit flag based on the non-zero amounts in regular fields in QME field.
sqlcmd !CXC_SQL_CMD_CONN_STRING! ^
  -v TPAId="%TPAId%" ^
     CarrierId="%CarrierId%" ^
     EIN="%EIN%" ^
     ServiceType="%ServiceType%" ^
     FromDate="%FromDate%" ^
     ToDate="%ToDate%" ^
     CXCIDList="%CXCIDList%" ^
     ClaimID="%ClaimID%" ^
	-i GDI_UpdateCoverageFlagsAndRestoreFromOrg.sql


set operationName="Reprocess - Process Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
if errorlevel 1 goto ENGINEERROR

REM Based on the bit flag, Reset regular field which have already been processed
sqlcmd !CXC_SQL_CMD_CONN_STRING! ^
   -v TPAId="%TPAId%" ^
      CarrierId="%CarrierId%" ^
      EIN="%EIN%" ^
	  ServiceType="%ServiceType%" ^
      FromDate="%FromDate%" ^
      ToDate="%ToDate%" ^
	-i GDI_ResetProcessedAmountsUsingOldCoverage.sql


sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDI_CancelMatchingClaimsWithDifferentClaimNumbers.sql

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql > nul
CXCEngine GDI_ClaimAgg GDI_ClaimAgg
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe GDI_ClaimPostAgg GDI_ClaimPostAgg
if errorlevel 1 goto ENGINEERROR 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Reprocess - Generate LH1 Claim Files"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine GDI_RClaimGen GDI_RClaimGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql > nul
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Reprocess - Generate Manual Claim File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine GDI_RManualClaimGen GDI_RManualClaimGen

CXCEngine.exe GDI_RManualPatientGen GDI_RManualPatientGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


set operationName="Reprocess- Update Metric Table"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

rem CXCEngine.exe GDI_MetricUpdate GDI_MetricUpdate
rem if errorlevel 1 goto ENGINEERROR

rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


set operationName="Reprocess - Send Audit Report to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

rem CXCEngine GDI_RAudit GDI_RAudit
rem if errorlevel 1 goto ENGINEERROR

rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



REM Based on the bit flag, put back the amount(s) from org fields into Regular fields
sqlcmd !CXC_SQL_CMD_CONN_STRING! ^
  -v TPAId="%TPAId%" ^
     CarrierId="%CarrierId%" ^
     EIN="%EIN%" ^
	 ServiceType="%ServiceType%" ^
     FromDate="%FromDate%" ^
     ToDate="%ToDate%" ^
	-i GDI_RestorePreviouslyProcessedAmounts.sql



goto GDIEND

:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto GDIEND


:GDIERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto GDIEND


:GDIEND
