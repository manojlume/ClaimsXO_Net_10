@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd


CXCEngine.exe GDI_ClientIns GDI_ClientIns
CXCEngine.exe GDI_EligibilityFilterIns GDI_EligibilityFilterIns
CXCEngine.exe GDI_NonParticipantFilterIns GDI_NonParticipantFilterIns

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CXC_UpdateStats.sql 
CXCEngine.exe GDIHPHCMed_ClaimIns GDIHPHCMed_ClaimIns
CXCEngine.exe GDIHPHCPharma_ClaimIns GDIHPHCPharma_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CXC_UpdateStats.sql 
CXCEngine.exe GDIAnthem_ClaimIns GDIAnthem_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CXC_UpdateStats.sql 
rem CXCEngine.exe GDIAetnaMed_ClaimIns GDIAetnaMed_ClaimIns
rem CXCEngine.exe GDIAetnaPharma_ClaimIns GDIAetnaPharma_ClaimIns
CXCEngine.exe GDIAetnaWeeklyStdMedical_ClaimIns GDIAetnaWeeklyStdMedical_ClaimIns
CXCEngine.exe GDIAetnaWeeklyStdPharma_ClaimIns GDIAetnaWeeklyStdPharma_ClaimIns
rem CXCEngine.exe GDIMaineSense_ClaimIns GDIMaineSense_ClaimIns
CXCEngine.exe GDIHealthPlans_ClaimIns GDIHealthPlans_ClaimIns
CXCEngine.exe GDIPatientAdvocate_ClaimIns GDIPatientAdvocate_ClaimIns
CXCEngine.exe GDIPatientAdvocatePharma_ClaimIns GDIPatientAdvocatePharma_ClaimIns
CXCEngine.exe GDIConnectiCareClaim_ClaimIns GDIConnectiCareClaim_ClaimIns
CXCEngine.exe GDICigna_ClaimIns GDICigna_ClaimIns
CXCEngine.exe GDICignaDental_ClaimIns GDICignaDental_ClaimIns
CXCEngine.exe GDITuftsMedical_ClaimIns GDITuftsMedical_ClaimIns
rem CXCEngine.exe GDITuftsTempMedical_ClaimIns GDITuftsTempMedical_ClaimIns
CXCEngine.exe GDIAFIMedicare_ClaimIns GDIAFIMedicare_ClaimIns
CXCEngine.exe GDIValenceMedical_ClaimIns GDIValenceMedical_ClaimIns
CXCEngine.exe GDIValencePharma_ClaimIns GDIValencePharma_ClaimIns
CXCEngine.exe GDIUHC_ClaimIns GDIUHC_ClaimIns
CXCEngine.exe GDIFallonHealth_ClaimIns GDIFallonHealth_ClaimIns

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CXC_UpdateStats.sql 

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i GDI_CancelMatchingClaimsWithDifferentClaimNumbers.sql
CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg

 
CXCEngine.exe GDI_ClaimGen GDI_ClaimGen
rem CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen
CXCEngine.exe GDI_ManualPatientGen GDI_ManualPatientGen
CXCEngine.exe GDI_AggReportGen GDI_AggReportGen


CXCEngine.exe GDI_Audit GDI_Audit

CXCEngine.exe GDI_NewProviderPopulate GDI_NewProviderPopulate

goto GDIEND


:GDIEND
