Call SetEnv.cmd

 
CXCEngine.exe GDI_ClientIns GDI_ClientIns

CXCEngine.exe GDIAetnaMonthlyMedical_ClaimIns GDIAetnaMonthlyMedical_ClaimIns
CXCEngine.exe GDIAetnaMonthlyPharma_ClaimIns GDIAetnaMonthlyPharma_ClaimIns
 

CXCEngine.exe GDI_ClaimProc GDI_ClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i CancelMatchingClaimsWithDifferentClaimNumbers.sql
CXCEngine.exe GDI_ClaimAgg GDI_ClaimAgg


CXCEngine.exe GDIAetnaMonthly_ClaimGen GDIAetnaMonthly_ClaimGen
CXCEngine.exe GDI_ManualClaimGen GDI_ManualClaimGen
CXCEngine.exe GDI_AggReportGen GDI_AggReportGen


CXCEngine.exe GDIAetnaMonthly_Audit GDIAetnaMonthly_Audit
