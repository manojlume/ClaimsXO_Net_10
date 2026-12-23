Call SetEnv.cmd


CXCEngine.exe BCBSMAMedicalRecoveryClaim_Ins BCBSMAMedicalRecoveryClaim_Ins
CXCEngine.exe BCBSMAPharmaRecoveryClaim_Ins BCBSMAPharmaRecoveryClaim_Ins



sqlcmd -E -S %CXCHOST% -d %CXCDB% -i update_PayTheProvider_script.sql

CXCEngine.exe ClaimProc CXCProc_Claim
CXCEngine.exe ClaimAgg CXCAgg_Claim
CXCEngine.exe To_TWI_ClaimGen TWI_Claim


CXCEngine.exe CXCAUDIT CXCAUDIT

