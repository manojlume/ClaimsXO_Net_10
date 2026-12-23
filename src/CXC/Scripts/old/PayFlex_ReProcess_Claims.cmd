Call SetEnv.cmd

SETLOCAL ENABLEDELAYEDEXPANSION
 
CXCEngine.exe PayFlex_GroupMapIns PayFlex_GroupMapIns

CXCEngine.exe PayFlex_EligibilityFilterIns PayFlex_EligibilityFilterIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_ReverseGroupMap_Eligibility.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

rem sqlcmd -E -S %CXCHOST% -d %CXCDB% -i   PayFlex_Update_Group_to_EIN_In_ConsolidatedClaims.sql
rem sqlcmd -E -S %CXCHOST% -d %CXCDB% -i   PayFlex_Update_EIN_In_Claims.sql 
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i   PayFlex_Reset_ConsolidatedClaims.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_ConsolidatedClaimProc PayFlex_ConsolidatedClaimProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 


CXCEngine.exe PayFlex_RManualEmployeeGen PayFlex_RManualEmployeeGen
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexClaims_RAudit PayFlexClaims_RAudit
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 
 

 
