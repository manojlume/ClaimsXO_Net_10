@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  

set /a "errorCode=0"

set operationName="Insert Eligiblity"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_ClientIns GDI_ClientIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe GDI_EligibilityFilterIns GDI_EligibilityFilterIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe GDI_EmployerRuleIns GDI_EmployerRuleIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe GDI_NonParticipantFilterIns GDI_NonParticipantFilterIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Insert Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDIHPHCMed_ClaimIns GDIHPHCMed_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - HPHC Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIHPHCPharma_ClaimIns GDIHPHCPharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - HPHC Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  

CXCEngine.exe GDIAnthem_ClaimIns GDIAnthem_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Anthem" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  


CXCEngine.exe GDIAnthemWithSG_ClaimIns GDIAnthemWithSG_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - AnthemWithSG" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  


CXCEngine.exe GDIAnthemMEABT_ClaimIns GDIAnthemMEABT_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - AnthemMEABT" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  



rem CXCEngine.exe GDIAetnaMed_ClaimIns GDIAetnaMed_ClaimIns

rem CXCEngine.exe GDIAetnaPharma_ClaimIns GDIAetnaPharma_ClaimIns

CXCEngine.exe GDIAetnaWeeklyStdMedical_ClaimIns GDIAetnaWeeklyStdMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Aetna Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIAetnaWeeklyStdPharma_ClaimIns GDIAetnaWeeklyStdPharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Aetna Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

rem CXCEngine.exe GDIMaineSense_ClaimIns GDIMaineSense_ClaimIns

CXCEngine.exe GDIHealthPlans_ClaimIns GDIHealthPlans_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - HealthPlans" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIPatientAdvocate_ClaimIns GDIPatientAdvocate_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - PatientAdvocate" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIPatientAdvocatePharma_ClaimIns GDIPatientAdvocatePharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - PatientAdvocate Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIConnectiCareClaim_ClaimIns GDIConnectiCareClaim_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - CTCare" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDITuftsMedical_ClaimIns GDITuftsMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Tufts Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe GDITuftsPharma_ClaimIns GDITuftsPharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Tufts Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


rem CXCEngine.exe GDITuftsTempMedical_ClaimIns GDITuftsTempMedical_ClaimIns

CXCEngine.exe GDIAFIMedicare_ClaimIns GDIAFIMedicare_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - AFI" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIValenceMedical_ClaimIns GDIValenceMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Valence Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIValencePharma_ClaimIns GDIValencePharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Valence Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIFallonHealth_ClaimIns GDIFallonHealth_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - FallonHealth" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIMMS_ClaimIns GDIMMS_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - MMS" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe AllwaysMedical_ClaimIns AllwaysMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Allways Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe AllwaysBehavioralHealth_ClaimIns AllwaysBehavioralHealth_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Allways Behavioral Health" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe AllwaysPharma_ClaimIns AllwaysPharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Allways Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe CommunityHealthOptions_ClaimIns CommunityHealthOptions_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - CHO" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe GDIFacetsCtCare_ClaimIns GDIFacetsCtCare_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - FacetsCTCare" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIBSNENYMedicalClaim_ClaimIns GDIBSNENYMedicalClaim_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - BSNENYMedical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIBSNENYPharmaClaim_ClaimIns GDIBSNENYPharmaClaim_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - BSNENYPharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)



CXCEngine.exe HNE_ClaimIns HNE_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - HNE" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe GDIUHCMedical_ClaimIns GDIUHCMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - UHC Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDIUHCPharma_ClaimIns GDIUHCPharma_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - UHC Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

REM CXCEngine.exe GDIUHCCDDMedical_ClaimIns GDIUHCCDDMedical_ClaimIns
REM if errorlevel 1 (
REM sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - UHC CDD Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
REM )

REM CXCEngine.exe GDIUHCCDDPharma_ClaimIns GDIUHCCDDPharma_ClaimIns
REM if errorlevel 1 (
REM sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - UHC CDD Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
REM )

CXCEngine.exe GDIUltraBenefitsMedical_ClaimIns GDIUltraBenefitsMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - UB" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe GDI_CignaMedical_ClaimIns GDI_CignaMedical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - Cigna Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

rem CXCEngine.exe GDIMVPMedical_ClaimIns GDIMVPMedical_ClaimIns
rem if errorlevel 1 (
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - MVP Medical" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
rem )

rem CXCEngine.exe GDIMVPPharma_ClaimIns GDIMVPPharma_ClaimIns
rem if errorlevel 1 (
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName="Insert Claims Failed - MVP Pharama" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
rem )

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql  

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Process Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
if errorlevel 1 goto ENGINEERROR


sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDI_CancelMatchingClaimsWithDifferentClaimNumbers.sql

rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDI_UpdateProcessedStatusForALGTargetSystem.sql

CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg
if errorlevel 1 goto ENGINEERROR


CXCEngine.exe GDI_ClaimPostAgg GDI_ClaimPostAgg
if errorlevel 1 goto ENGINEERROR 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

set operationName="Generate ALG Claim Files"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_ALGClaimGen GDI_ALGClaimGen
if errorlevel 1 goto ENGINEERROR

set operationName="Generate LH1 Claim Files"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_ClaimGen GDI_ClaimGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Generate Manual Claim File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen

CXCEngine.exe GDI_ManualPatientGen GDI_ManualPatientGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



rem set operationName="Generate Aggregate Report"
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
rem 
rem CXCEngine.exe GDI_AggReportGen GDI_AggReportGen
rem if errorlevel 1 goto ENGINEERROR
rem 
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



set operationName="Update Metric Table"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_MetricUpdate GDI_MetricUpdate
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul




set operationName="Send Audit Report to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe GDI_Audit GDI_Audit
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



rem set operationName="Populate New Providers"
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
rem 
rem CXCEngine.exe GDI_NewProviderPopulate GDI_NewProviderPopulate
rem if errorlevel 1 goto ENGINEERROR
rem 
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto GDIEND

:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto GDIERROR

:GDIERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto GDIEND


:GDIEND