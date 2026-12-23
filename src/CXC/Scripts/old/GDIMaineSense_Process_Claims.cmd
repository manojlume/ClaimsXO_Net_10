Call SetEnv.cmd

 
CXCEngine.exe GDI_ClientIns GDI_ClientIns

CXCEngine.exe GDIMaineSense_ClaimIns GDIMaineSense_ClaimIns
 

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CancelMatchingClaimsWithDifferentClaimNumbers.sql
CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg


CXCEngine.exe GDIMaineSense_ClaimGen GDIMaineSense_ClaimGen
CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen
CXCEngine.exe GDI_AggReportGen GDI_AggReportGen


CXCEngine.exe GDIMaineSense_Audit GDIMaineSense_Audit
