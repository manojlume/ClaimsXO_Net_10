@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call GDIST_SetEnv.cmd

set /a "errorCode=0"

if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call GDIST_Set_TPAEmailAddress_In_StateParams.cmd
)

echo Beginning Claims Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Claims Processing" -m "Beginning Claims Processing" !CXC_SMTP_CONN_STRING!


set operationName="Insert and Process Eligiblity"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i GDIST_Insert_OperationState.sql > nul

CXCEngine.exe GDIST_GroupMapIns GDIST_GroupMapIns
if errorlevel 1 goto ENGINEERROR


CXCEngine.exe GDIST_EmployerRuleIns GDIST_EmployerRuleIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe GDIST_EligibilityFilterIns GDIST_EligibilityFilterIns
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul

rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDIST_ReplaceGracePeriodEndDateInEligibility.sql
rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TpaId=%TPA_ID% -i GDIST_DeleteOldPlans.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul

rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDIST_ReverseGroupMap_Eligibility.sql
rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDIST_Update_ChannelSpecific_Employers.sql
rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 
	
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i GDIST_Insert_OperationState.sql > nul



set operationName="Reset XX Claims & Transactions"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i GDIST_Insert_OperationState.sql > nul

CXCEngine.exe GDIST_XXReset GDIST_XXReset
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i GDIST_Insert_OperationState.sql > nul










set operationName="Insert And Process Claims"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i GDIST_Insert_OperationState.sql > nul

CXCEngine.exe GDISTHPHCMed_ClaimIns GDISTHPHCMed_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTHPHCPharma_ClaimIns GDISTHPHCPharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTAnthem_ClaimIns GDISTAnthem_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTAnthemWithSG_ClaimIns GDISTAnthemWithSG_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTAnthemMEABT_ClaimIns GDISTAnthemMEABT_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTAetnaWeeklyStdMedical_ClaimIns GDISTAetnaWeeklyStdMedical_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTAetnaWeeklyStdPharma_ClaimIns GDISTAetnaWeeklyStdPharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTHealthPlans_ClaimIns GDISTHealthPlans_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTPatientAdvocate_ClaimIns GDISTPatientAdvocate_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTPatientAdvocatePharma_ClaimIns GDISTPatientAdvocatePharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

rem CXCEngine.exe GDISTConnectiCareClaim_ClaimIns GDISTConnectiCareClaim_ClaimIns
rem if errorlevel 1 goto ENGINEERROR
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTCigna_ClaimIns GDISTCigna_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTCignaDental_ClaimIns GDISTCignaDental_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTTuftsMedical_ClaimIns GDISTTuftsMedical_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTTuftsPharma_ClaimIns GDISTTuftsPharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTValenceMedical_ClaimIns GDISTValenceMedical_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTValencePharma_ClaimIns GDISTValencePharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTFallonHealth_ClaimIns GDISTFallonHealth_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTMMS_ClaimIns GDISTMMS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe AllwaysMedical_ClaimIns AllwaysMedical_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe AllwaysBehavioralHealth_ClaimIns AllwaysBehavioralHealth_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe AllwaysPharma_ClaimIns AllwaysPharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe CommunityHealthOptions_ClaimIns CommunityHealthOptions_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTFacetsCtCare_ClaimIns GDISTFacetsCtCare_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTBSNENYMedicalClaim_ClaimIns GDISTBSNENYMedicalClaim_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTBSNENYPharmaClaim_ClaimIns GDISTBSNENYPharmaClaim_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe HNE_ClaimIns HNE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTUHCMedical_ClaimIns GDISTUHCMedical_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTUHCCDDMedical_ClaimIns GDISTUHCCDDMedical_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTUHCCDDPharma_ClaimIns GDISTUHCCDDPharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTUltraBenefitsMedical_ClaimIns GDISTUltraBenefitsMedical_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDISTUHCPharma_ClaimIns GDISTUHCPharma_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

rem CXCEngine.exe GDISTMVPMedical_ClaimIns GDISTMVPMedical_ClaimIns
rem if errorlevel 1 goto ENGINEERROR
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul

rem CXCEngine.exe GDISTMVPPharma_ClaimIns GDISTMVPPharma_ClaimIns
rem if errorlevel 1 goto ENGINEERROR
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul



sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TpaId=%TPA_ID% -i GDIST_DeleteOldClaims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDIST_ResetReverseGroupMap_Claims.sql > nul 
rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 


CXCEngine.exe GDIST_PostClaimsIns GDIST_PostClaimsIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDIST_CheckDuplicateClaim GDIST_CheckDuplicateClaim 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDIST_ClaimProc GDIST_ClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDIST_ClaimAgg GDIST_ClaimAgg
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 


CXCEngine.exe GDIST_Consolidated_ClaimIns GDIST_Consolidated_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 


CXCEngine.exe GDIST_PostClaimsConsolidation GDIST_PostClaimsConsolidation
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 


sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TpaId=%TPA_ID% -i GDIST_Reset_ConsolidatedClaims.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

CXCEngine.exe GDIST_ConsolidatedClaimProc GDIST_ConsolidatedClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i GDIST_Insert_OperationState.sql > nul



rem rem CXCEngine.exe GDIST_ErrorFilesMove GDIST_ErrorFilesMove 
rem rem if errorlevel 1 goto ENGINEERROR
rem rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 



set operationName="Generate Manual Claim File"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i GDIST_Insert_OperationState.sql > nul

CXCEngine.exe GDIST_ManualEmployeeGen GDIST_ManualEmployeeGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i GDIST_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call GDIST_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe GDIST_ClaimsAudit GDIST_ClaimsAudit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i GDIST_UpdateStats.sql   > nul 


 
call GDIST_Substantiate_Transactions.cmd 
goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR


:TPAERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i GDIST_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
