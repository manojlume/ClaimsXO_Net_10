Call SetEnv.cmd

 
CXCEngine.exe GDI_ClientIns GDI_ClientIns

CXCEngine.exe GDIAetnaMed_ClaimIns GDIAetnaMed_ClaimIns
CXCEngine.exe GDIAetnaPharma_ClaimIns GDIAetnaPharma_ClaimIns
 

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CancelMatchingClaimsWithDifferentClaimNumbers.sql
CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg


CXCEngine.exe GDIAetna_ClaimGen GDIAetna_ClaimGen
CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen
CXCEngine.exe GDI_AggReportGen GDI_AggReportGen


CXCEngine.exe GDIAetna_Audit GDIAetna_Audit
