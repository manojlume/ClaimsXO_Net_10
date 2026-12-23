Call SetEnv.cmd

 
CXCEngine.exe GDI_ClientIns GDI_ClientIns

CXCEngine.exe GDIAnthemNH_ClaimIns GDIAnthemNH_ClaimIns
 

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CancelMatchingClaimsWithDifferentClaimNumbers.sql
CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg


CXCEngine.exe GDIAnthemNH_ClaimGen GDIAnthemNH_ClaimGen
CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen
CXCEngine.exe GDI_AggReportGen GDI_AggReportGen


CXCEngine.exe GDIAnthemNH_Audit GDIAnthemNH_Audit
