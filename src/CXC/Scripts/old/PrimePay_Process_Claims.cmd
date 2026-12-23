setlocal enabledelayedexpansion
call SetEnv.cmd
 
CXCEngine.exe PrimePay_EligibilityFilterIns PrimePay_EligibilityFilterIns 

CXCEngine.exe PrimePay_Substantiation_FilterIns PrimePay_Substantiation_FilterIns

CXCEngine.exe PrimePayConnectiCare_ClaimIns PrimePayConnectiCare_ClaimIns 

CXCEngine.exe PrimePayConnectiCareUBH_ClaimIns PrimePayConnectiCareUBH_ClaimIns

rem CXCEngine.exe PrimePayCoxHealth_MedicalClaimIns PrimePayCoxHealth_MedicalClaimIns

rem CXCEngine.exe PrimePayExcellusMedical_ClaimIns PrimePayExcellusMedical_ClaimIns

CXCEngine.exe PrimePay_ProviderGen PrimePay_ProviderGen

CXCEngine.exe PrimePay_ClaimProc PrimePay_ClaimProc

CXCEngine.exe PrimePay_ClaimAgg PrimePay_ClaimAgg

CXCEngine.exe PrimePay_ClaimGen PrimePay_ClaimGen

CXCEngine.exe PrimePay_ManualClaimGen PrimePay_ManualClaimGen


if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	set CURRENTDIR=%CD%
	%CXC_WINSCP_FOLDER%\put_PrimePay_files.cmd
	chdir /d %CURRENTDIR% 
	echo Pushed output files to PrimePay FTP server
)

CXCEngine.exe PrimePay_Audit PrimePay_Audit


 
