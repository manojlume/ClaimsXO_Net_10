Call SetEnv.cmd

 
CXCEngine.exe GDI_ClientIns GDI_ClientIns
CXCEngine.exe GDIAnthem_ClaimIns GDIAnthem_ClaimIns
 

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CancelMatchingClaimsWithDifferentClaimNumbers.sql
CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg


CXCEngine.exe GDIAnthem_ClaimGen GDIAnthem_ClaimGen
CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen
CXCEngine.exe GDI_AggReportGen GDI_AggReportGen


CXCEngine.exe GDIAnthem_Audit GDIAnthem_Audit
