@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd

set /a "errorCode=0"

if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Set_PayFlexEmailAddress_In_StateParams.cmd
)

echo Beginning Claims Processing...
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Beginning Claims Processing" -m "Beginning Claims Processing" !CXC_SMTP_CONN_STRING!


set operationName="Insert and Process Eligiblity"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

CXCEngine.exe PayFlex_GroupMapIns PayFlex_GroupMapIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PayFlex_ChannelSpecificFilterIns PayFlex_ChannelSpecificFilterIns
if errorlevel 1 goto ENGINEERROR

CXCEngine.exe PayFlex_EligibilityFilterIns PayFlex_EligibilityFilterIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_ReplaceGracePeriodEndDateInEligibility.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_DeleteOldPlans.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_ReverseGroupMap_Eligibility.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_Update_ChannelSpecific_Employers.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 
	
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul



set operationName="Reset XX Claims & Transactions"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

CXCEngine.exe PayFlex_XXReset PayFlex_XXReset
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul



set operationName="Insert And Process Claims"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

CXCEngine.exe PayFlexACS_ClaimIns PayFlexACS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAetna3rdParty_ClaimIns PayFlexAetna3rdParty_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAetnaHMO_ClaimIns PayFlexAetnaHMO_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAetnaNonIntegrated_ClaimIns PayFlexAetnaNonIntegrated_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAetnaRX_ClaimIns PayFlexAetnaRX_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAETNARXCUSTOM_ClaimIns PayFlexAETNARXCUSTOM_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAetnaTrad_ClaimIns PayFlexAetnaTrad_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAGD_ClaimIns PayFlexAGD_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexALLEGIANCE_ClaimIns PayFlexALLEGIANCE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexALLEGIANCECIGNAMT_ClaimIns PayFlexALLEGIANCECIGNAMT_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexALLIED_ClaimIns PayFlexALLIED_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAMERITAS_ClaimIns PayFlexAMERITAS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexANTHEM_ClaimIns PayFlexANTHEM_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexANTHEMCC_ClaimIns PayFlexANTHEMCC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexANTHEMCVS_ClaimIns PayFlexANTHEMCVS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexANTHEMINVISMC_ClaimIns PayFlexANTHEMINVISMC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexAPA_ClaimIns PayFlexAPA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexASR_ClaimIns PayFlexASR_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBS_ClaimIns PayFlexBCBS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSAL_ClaimIns PayFlexBCBSAL_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSAR_ClaimIns PayFlexBCBSAR_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSFL_ClaimIns PayFlexBCBSFL_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSGA_ClaimIns PayFlexBCBSGA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSID_ClaimIns PayFlexBCBSID_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSIL_ClaimIns PayFlexBCBSIL_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSKC_ClaimIns PayFlexBCBSKC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSKS_ClaimIns PayFlexBCBSKS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSMA_ClaimIns PayFlexBCBSMA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSMI_ClaimIns PayFlexBCBSMI_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSNC_ClaimIns PayFlexBCBSNC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSNECC_ClaimIns PayFlexBCBSNECC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSPA_ClaimIns PayFlexBCBSPA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBCBSROCH_ClaimIns PayFlexBCBSROCH_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexBENECARD_ClaimIns PayFlexBENECARD_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexCARE_ClaimIns PayFlexCARE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexCaremark_ClaimIns PayFlexCaremark_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexCatamaran_ClaimIns PayFlexCatamaran_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexCBCBS_ClaimIns PayFlexCBCBS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexCigna_ClaimIns PayFlexCigna_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexCONNC_ClaimIns PayFlexCONNC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexCVSCARE_ClaimIns PayFlexCVSCARE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDAVISVISION_ClaimIns PayFlexDAVISVISION_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDEARBORN_ClaimIns PayFlexDEARBORN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDEL_ClaimIns PayFlexDEL_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADEN_ClaimIns PayFlexDELTADEN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELDEN_ClaimIns PayFlexDELDEN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

CXCEngine.exe PayFlexDELTADENTALAZ_ClaimIns PayFlexDELTADENTALAZ_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALCA_ClaimIns PayFlexDELTADENTALCA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALCO_ClaimIns PayFlexDELTADENTALCO_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALGA_ClaimIns PayFlexDELTADENTALGA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALIL_ClaimIns PayFlexDELTADENTALIL_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALIN_ClaimIns PayFlexDELTADENTALIN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALMA_ClaimIns PayFlexDELTADENTALMA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALMI_ClaimIns PayFlexDELTADENTALMI_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALMN_ClaimIns PayFlexDELTADENTALMN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALNE_ClaimIns PayFlexDELTADENTALNE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALNJ_ClaimIns PayFlexDELTADENTALNJ_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALNY_ClaimIns PayFlexDELTADENTALNY_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALOH_ClaimIns PayFlexDELTADENTALOH_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALPA_ClaimIns PayFlexDELTADENTALPA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALTN_ClaimIns PayFlexDELTADENTALTN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALTX_ClaimIns PayFlexDELTADENTALTX_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALVA_ClaimIns PayFlexDELTADENTALVA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTADENTALWI_ClaimIns PayFlexDELTADENTALWI_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELWI_ClaimIns PayFlexDELWI_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexDELTAWDS_ClaimIns PayFlexDELTAWDS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexEBCBS_ClaimIns PayFlexEBCBS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexERX_ClaimIns PayFlexERX_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexEXPRESS_ClaimIns PayFlexEXPRESS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexEyemed_ClaimIns PayFlexEyemed_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexFCH_ClaimIns PayFlexFCH_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexGUARDIAN_ClaimIns PayFlexGUARDIAN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexGUARDIANDENTALNY_ClaimIns PayFlexGUARDIANDENTALNY_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHBCBS_ClaimIns PayFlexHBCBS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHCSC_ClaimIns PayFlexHCSC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHCSCCC_ClaimIns PayFlexHCSCCC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHEALTHALLIANCEILMED_ClaimIns PayFlexHEALTHALLIANCEILMED_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHEALTHCOMP_ClaimIns PayFlexHEALTHCOMP_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHealthPartners_ClaimIns PayFlexHealthPartners_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHEALTHPLANWV_ClaimIns PayFlexHEALTHPLANWV_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHEE_ClaimIns PayFlexHEE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHIGHMARK_ClaimIns PayFlexHIGHMARK_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHIGHMARKMN_ClaimIns PayFlexHIGHMARKMN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHIGHMARKPA_ClaimIns PayFlexHIGHMARKPA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHMSA_ClaimIns PayFlexHMSA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHSPAN_ClaimIns PayFlexHSPAN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexHUMANA_ClaimIns PayFlexHUMANA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexIA_ClaimIns PayFlexIA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexIHA_ClaimIns PayFlexIHA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexKaiser_ClaimIns PayFlexKaiser_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexKAISERCA_ClaimIns PayFlexKAISERCA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexMEDCO_ClaimIns PayFlexMEDCO_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexMEDICA_ClaimIns PayFlexMEDICA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexMETLIFE_ClaimIns PayFlexMETLIFE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexMERITAIN_ClaimIns PayFlexMERITAIN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexMIHS_ClaimIns PayFlexMIHS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexMMO_ClaimIns PayFlexMMO_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexNATIONALSCRIPT_ClaimIns PayFlexNATIONALSCRIPT_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexNAV_ClaimIns PayFlexNAV_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexOPT_ClaimIns PayFlexOPT_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexOPTUM_ClaimIns PayFlexOPTUM_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexOPTUMRX_ClaimIns PayFlexOPTUMRX_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexPARAMOUNTDENTALIN_ClaimIns PayFlexPARAMOUNTDENTALIN_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexPCS_ClaimIns PayFlexPCS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexPEBP_ClaimIns PayFlexPEBP_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexPHARMAVAILGA_ClaimIns PayFlexPHARMAVAILGA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexPRIORITYHEALTH_ClaimIns PayFlexPRIORITYHEALTH_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexQUARTZ_ClaimIns PayFlexQUARTZ_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexRHC_ClaimIns PayFlexRHC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexRXB_ClaimIns PayFlexRXB_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexSAVRX_ClaimIns PayFlexSAVRX_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexSCRIPTCARE_ClaimIns PayFlexSCRIPTCARE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexSIC_ClaimIns PayFlexSIC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexSOLSTICE_ClaimIns PayFlexSOLSTICE_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexSOUTHERNSCRIPTS_ClaimIns PayFlexSOUTHERNSCRIPTS_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexSPECTERA_ClaimIns PayFlexSPECTERA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexSUPERIORVISION_ClaimIns PayFlexSUPERIORVISION_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexTOTALSCR_ClaimIns PayFlexTOTALSCR_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexTRUSTMARKMD_ClaimIns PayFlexTRUSTMARKMD_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexUCADND_ClaimIns PayFlexUCADND_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexUCCI_ClaimIns PayFlexUCCI_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexUHC_ClaimIns PayFlexUHC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlexUMR_ClaimIns PayFlexUMR_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql    > nul

CXCEngine.exe PayFlexUNITEDHC_ClaimIns PayFlexUNITEDHC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql    > nul

CXCEngine.exe PayFlexUPMC_ClaimIns PayFlexUPMC_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql    > nul

CXCEngine.exe PayFlexVBA_ClaimIns PayFlexVBA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

CXCEngine.exe PayFlexVSP_ClaimIns PayFlexVSP_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul

CXCEngine.exe PayFlexWHA_ClaimIns PayFlexWHA_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul


sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_DeleteOldClaims.sql 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_ResetReverseGroupMap_Claims.sql > nul 
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlex_CheckDuplicateClaim PayFlex_CheckDuplicateClaim 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlex_ClaimProc PayFlex_ClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlex_ClaimAgg PayFlex_ClaimAgg
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 


CXCEngine.exe PayFlex_Consolidated_ClaimIns PayFlex_Consolidated_ClaimIns
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_FlagOldConsolidatedClaims.sql
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd !CXC_SQL_CMD_CONN_STRING! -i PayFlex_Reset_ConsolidatedClaims.sql
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlex_ConsolidatedClaimProc PayFlex_ConsolidatedClaimProc
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul



set operationName="Generate Manual Claim File"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

CXCEngine.exe PayFlex_ErrorFilesMove PayFlex_ErrorFilesMove 
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

CXCEngine.exe PayFlex_ManualEmployeeGen PayFlex_ManualEmployeeGen
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	call PayFlex_Set_CXCEmailAddress_In_StateParams.cmd
)
CXCEngine.exe PayFlexClaims_Audit PayFlexClaims_Audit
if errorlevel 1 goto ENGINEERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i PayFlex_UpdateStats.sql   > nul 


 
call PayFlex_Substantiate_Transactions.cmd 
goto TPAEND


:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto TPAERROR


:TPAERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
