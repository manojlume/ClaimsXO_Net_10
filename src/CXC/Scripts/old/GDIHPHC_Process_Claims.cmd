Call SetEnv.cmd

CXCEngine.exe GDI_PPControlIns GDI_PPControlIns
CXCEngine.exe GDI_ClientIns GDI_ClientIns
CXCEngine.exe GDIHPHC_ClaimIns GDIHPHC_ClaimIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i UpdateTargetSystemForGDIHPHCClaims.sql


CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CancelMatchingClaimsWithDifferentClaimNumbers.sql
CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg


CXCEngine.exe GDIHPHC_ClaimGen GDIHPHC_ClaimGen
CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen
CXCEngine.exe GDI_AggReportGen GDI_AggReportGen

CXCEngine.exe GDIHPHC_Audit GDIHPHC_Audit
