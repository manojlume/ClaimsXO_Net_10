Call SetEnv.cmd

CXCEngine.exe From_ABCBS_ClaimIns ABCBS_Claim
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_ServiceType_For_TASC_ABCBS_Claims.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i update_saaid_script.sql
CXCEngine.exe From_ABCBS_DentalTxtClaimIns ABCBS_DentalTxtClaim


CXCEngine.exe From_BCBSMA_ClaimIns BCBSMA_Claim
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_EIN_For_BCBSMA_Claims.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i update_ProviderTaxId_ForBCBSMAClaims.sql
rem CXCEngine.exe BCBSMAMedicalRecoveryClaim_Ins BCBSMAMedicalRecoveryClaim_Ins
rem CXCEngine.exe BCBSMAPharmaRecoveryClaim_Ins BCBSMAPharmaRecoveryClaim_Ins

CXCEngine.exe From_HP_MedicalClaimIns HP_MedicalClaim
CXCEngine.exe From_HP_PharmaClaimIns HP_PharmaClaim	
CXCEngine.exe PhysPlus_ClaimIns PhysPlus_ClaimIns
 

rem IF NOT EXIST \ftp\PP\*CLAIM*.TXT GOTO CONTPP
  rem IF NOT EXIST \ftp\PP\*PRV*.TXT GOTO CONTPP1
    rem CXCEngine.exe PP_MedicalClaimIns PP_MedicalClaim
    rem GOTO CONTPP
rem :CONTPP1
   rem \bin\blat276\full\blat.exe -to alerts@cxcnetwork.com -subject "PROBLEM: PhysPlus Provider file missing" -body "Check the PP claim file processing"
rem :CONTPP

CXCEngine.exe CoventryMemberMapIns CoventryMemberMapIns
CXCEngine.exe CoventryClaimIns CoventryClaim

CXCEngine UHCRVPharma_ClaimIns UHCRVPharma_ClaimIns
CXCEngine UHCRVMedical_ClaimIns UHCRVMedical_ClaimIns


CXCEngine HlthPlusMedClaimIns HlthPlusMedClaim
CXCEngine HlthPlusPharmaClaimIns HlthPlusPharmaClaim
CXCEngine IHSClaimIns IHSClaim
CXCEngine BCBSILClaimIns BCBSILClaim

rem Process CarolinaCare claims on Mondays only.
if %DATE:~0,3%==Mon ( CXCEngine MMOHClaimIns MMOHClaim )

CXCEngine.exe Avera_ClaimIns Avera_ClaimIns
CXCEngine.exe UnityHealth_ClaimIns UnityHealth_ClaimIns
CXCEngine.exe GHC_MedicalClaimIns GHC_MedicalClaimIns
CXCEngine.exe GHC_PharmaClaimIns GHC_PharmaClaimIns
CXCEngine.exe AmeritasDent_ClaimIns AmeritasDent_ClaimIns
CXCEngine UMR_ClaimIns UMR_ClaimIns 
CXCEngine.exe CoxHealth_MedicalClaimIns CoxHealth_MedicalClaimIns
CXCEngine.exe DeltaDentalAR_ClaimIns DeltaDentalAR_ClaimIns

CXCEngine.exe BCBSMIMedical_ClaimIns BCBSMIMedical_ClaimIns

CXCEngine.exe  Wellmark_ClaimIns Wellmark_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_Processed_For_Wellmrk_LegacyClaims.sql
CXCEngine.exe HumanaMedical_ClaimIns HumanaMedical_ClaimIns 
CXCEngine.exe HumanaPharma_ClaimIns HumanaPharma_ClaimIns
CXCEngine.exe  MercyCare_ClaimIns MercyCare_ClaimIns

CXCEngine.exe BCBSTNMedical_ClaimIns BCBSTNMedical_ClaimIns
CXCEngine.exe BCBSTNPharma_ClaimIns BCBSTNPharma_ClaimIns

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i update_PayTheProvider_script.sql

CXCEngine.exe ClaimProc CXCProc_Claim
CXCEngine.exe ClaimAgg CXCAgg_Claim
CXCEngine.exe To_TWI_ClaimGen TWI_Claim

REM Code to create separate files for dependent care claims
IF NOT EXIST \ftp\IHS\depcare\pypdc*.txt GOTO END
move /Y \ftp\IHS\depcare\pypdc*.txt \ftp\IHS
CXCEngine IHSClaimIns IHSClaim
CXCEngine.exe ClaimProc CXCProc_Claim
CXCEngine.exe ClaimAgg CXCAgg_Claim
CXCEngine.exe To_TWI_ClaimGen TWI_Claim
:END

CXCEngine.exe CXCAUDIT CXCAUDIT

