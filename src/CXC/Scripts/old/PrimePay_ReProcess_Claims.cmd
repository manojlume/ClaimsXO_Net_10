setlocal enabledelayedexpansion
call SetEnv.cmd
 
CXCEngine.exe PrimePay_EligibilityFilterIns PrimePay_EligibilityFilterIns 

CXCEngine.exe PrimePay_Substantiation_FilterIns PrimePay_Substantiation_FilterIns

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PrimePay_Update_Processed_For_CtCare_UBH_NOPART_Claims.sql
 
CXCEngine.exe PrimePay_Prepare_ClaimReProc PrimePay_Prepare_ClaimReProc

CXCEngine.exe PrimePay_ClaimProc PrimePay_ClaimProc

CXCEngine.exe PrimePay_ClaimAgg PrimePay_ClaimAgg
 
CXCEngine.exe PrimePay_RClaimGen PrimePay_RClaimGen

CXCEngine.exe PrimePay_RManualClaimGen PrimePay_RManualClaimGen

if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	set CURRENTDIR=%CD%
	%CXC_WINSCP_EXE_WITH_PATH%\put_PrimePay_files.cmd
	chdir /d %CURRENTDIR% 
	echo Pushed output files to PrimePay FTP server
)

CXCEngine.exe PrimePay_RAudit PrimePay_RAudit

 