Call SetEnv.cmd

SETLOCAL ENABLEDELAYEDEXPANSION

CXCEngine.exe PayFlex_GroupMapIns PayFlex_GroupMapIns
 
CXCEngine.exe PayFlex_EligibilityFilterIns PayFlex_EligibilityFilterIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_DeleteOldPlans.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_ReverseGroupMap_Eligibility.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexAetna3rdParty_ClaimIns PayFlexAetna3rdParty_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexAetnaHMO_ClaimIns PayFlexAetnaHMO_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexAetnaNonIntegrated_ClaimIns PayFlexAetnaNonIntegrated_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexAetnaRX_ClaimIns PayFlexAetnaRX_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexAetnaTrad_ClaimIns PayFlexAetnaTrad_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexBCBSKC_ClaimIns PayFlexBCBSKC_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexBCBSROCH_ClaimIns PayFlexBCBSROCH_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexCaremark_ClaimIns PayFlexCaremark_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexCatamaran_ClaimIns PayFlexCatamaran_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexCigna_ClaimIns PayFlexCigna_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexDeltaDental_ClaimIns PayFlexDeltaDental_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql

CXCEngine.exe PayFlexExpressScripts_ClaimIns PayFlexExpressScripts_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexEyemed_ClaimIns PayFlexEyemed_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexHBCBS_ClaimIns PayFlexHBCBS_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexHCSC_ClaimIns PayFlexHCSC_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexHealthPartners_ClaimIns PayFlexHealthPartners_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexKaiser_ClaimIns PayFlexKaiser_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexOptium_ClaimIns PayFlexOptium_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexUHC_ClaimIns PayFlexUHC_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexVSP_ClaimIns PayFlexVSP_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_CheckDuplicateClaim PayFlex_CheckDuplicateClaim 
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_ClaimProc PayFlex_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_ClaimAgg PayFlex_ClaimAgg
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 


timeout /t 900 /nobreak


CXCEngine.exe PayFlex_Consolidated_ClaimIns PayFlex_Consolidated_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 


sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_FlagOldConsolidatedClaims.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 


CXCEngine.exe PayFlex_ConsolidatedClaimProc PayFlex_ConsolidatedClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 


CXCEngine.exe PayFlex_ManualEmployeeGen PayFlex_ManualEmployeeGen
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexClaims_Audit PayFlexClaims_Audit
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 
 

 
