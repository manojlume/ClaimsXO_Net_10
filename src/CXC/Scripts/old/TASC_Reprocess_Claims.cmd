Call SetEnv.cmd

rem this does not include COT Pharma claims

rem sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_EIN_And_CarrierId_For_BCBSIL.sql

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_Processed_And_TPAParticipantId_For_TASC_Claims.sql

CXCEngine ClaimProc CXCProc_Claim

CXCEngine ClaimAgg CXCAgg_Claim

CXCEngine To_TWI_ClaimGen TWI_Claim

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_Processed_And_TPAParticipantId_For_TASC_DepCare_Claims.sql

CXCEngine ClaimProc CXCProc_Claim

CXCEngine ClaimAgg CXCAgg_Claim

CXCEngine To_TWI_ClaimGen TWI_Claim

rem Generate consolidated audit report and exception report

CXCEngine CXCAUDIT_REPROCESS CXCAUDIT_REPROCESS

CXCEngine EXCEPTION_REPORT EXCEPTION_REPORT
