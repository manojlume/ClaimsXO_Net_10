echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v DBName=%CXCDB% LogicalLogFileName=%CXCDB_LOGICAL_LOGFILENAME% -i CXC_UpdateStats.sql > nul 
set /a "errorCode=0"



set operationName="Insert Eligiblity"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe HSABank_EligibilityFilterIns HSABank_EligibilityFilterIns 
if errorlevel 1 goto ENGINEERROR
  
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul




set operationName="Insert Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe HSABank_CollHlth_ClaimIns HSABank_CollHlth_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - CollectiveHealth" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_DeltaDentalVA_ClaimIns HSABank_DeltaDentalVA_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDentalVA" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_AetnaWeekly_Medical_Dental_ClaimIns HSABank_AetnaWeekly_Medical_Dental_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Aetna" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_UHC_Medical_ClaimIns HSABank_UHC_Medical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - UHC" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_VSP_Vision_ClaimIns HSABank_VSP_Vision_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - VSP" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_CareFirst_Medical_ClaimIns HSABank_CareFirst_Medical_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - CareFirst" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


CXCEngine.exe HSABank_CollHlth_Pharma_ClaimIns HSABank_CollHlth_Pharma_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - CollectiveHealth Pharma" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_CollHlth_Dental_ClaimIns HSABank_CollHlth_Dental_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - CollectiveHealth Dental" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_Kaiser_ClaimIns HSABank_Kaiser_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Kaiser" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_CignaMedical_ClaimIns HSABank_CignaMedical_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Cigna" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_AnthemDecare_Dental_ClaimIns HSABank_AnthemDecare_Dental_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - AnthemDecare Dental" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_Medica_ClaimIns HSABank_Medica_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Medica" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_DeltaDentalMN_ClaimIns HSABank_DeltaDentalMN_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDentalMN" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_DeltaDentalMI_ClaimIns HSABank_DeltaDentalMI_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDentalMI" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_EyeMed_Vision_ClaimIns HSABank_EyeMed_Vision_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - EyeMedVision" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_Luminare_ClaimIns HSABank_Luminare_ClaimIns
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Luminare" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_ModaHealth_ClaimIns HSABank_ModaHealth_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - ModaHealth" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)


CXCEngine.exe HSABank_DeltaDentalCA_ClaimIns HSABank_DeltaDentalCA_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDentalCA" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_CignaDental_ClaimIns HSABank_CignaDental_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - CignaDental" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_DeltaDentalIL_ClaimIns HSABank_DeltaDentalIL_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDentalIL" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_Horizon_BCBSNJ_Medical_ClaimIns HSABank_Horizon_BCBSNJ_Medical_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - HBCBCBSNJ" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_DeltaDental_ClaimIns HSABank_DeltaDental_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDental" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_Ameritas_Dental_ClaimIns HSABank_Ameritas_Dental_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Ameritas Dental" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_DeltaDentalMA_ClaimIns HSABank_DeltaDentalMA_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDentalMA" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_BCBSMN_ClaimIns HSABank_BCBSMN_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - BCBSMN" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_DeltaDentalKS_ClaimIns HSABank_DeltaDentalKS_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - DeltaDentalKS" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_BCBSKC_ClaimIns HSABank_BCBSKC_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - BCBSKC" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_Anthem_Vision_ClaimIns HSABank_Anthem_Vision_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Anthem" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_BCBSSC_ClaimIns HSABank_BCBSSC_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - BCBSSC" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_BCBSRI_ClaimIns HSABank_BCBSRI_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - BCBSRI" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

CXCEngine.exe HSABank_Regence_ClaimIns HSABank_Regence_ClaimIns 
if errorlevel 1 (
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName="Insert Claims Failed - Regence" ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
)

set operationName="Process Claims"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe HSABank_ClaimProc HSABank_ClaimProc
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul





set operationName="Generate WEX Claim Import File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe HSABank_WexImport_ClaimGen HSABank_WexImport_ClaimGen
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

 
REM Get the current day of the week using PowerShell (returns full name like Monday, Tuesday, etc.)
for /f %%a in ('powershell -command "(Get-Date).DayOfWeek"') do set dayName=%%a
echo Today is: %dayName%

REM Check if CXC_SIMULATE_PROD_WORKFLOW is true
if /i "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
    REM Check if today is Thursday (4)
    if /i "%dayName%"=="Thursday" (
        echo Today is Thursday and hence running the Trigger File Gen step...

        set operationName="Generate Trigger File For BCBSIL"
		sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
		
		CXCEngine.exe HSAB_TriggeFile_Gen HSAB_TriggeFile_Gen
		if errorlevel 1 goto ENGINEERROR
		
		sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul
    ) else (
        echo Today is not Thursday. Skipping the Trigger File Gen step.
    )
) else (
    REM Run the step when the workflow is non-prod and regardless of the day
    echo Running the Trigger File Gen step...

    set operationName="Generate Trigger File For BCBSIL"
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
	
	CXCEngine.exe HSAB_TriggeFile_Gen HSAB_TriggeFile_Gen
	if errorlevel 1 goto ENGINEERROR
	
	sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul
)


rem if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
rem 	call HSABankFTP_Push_Files.cmd
rem 	echo Pushed output files to HSABank FTP server
rem )



set operationName="Update Metric Table"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe HSABank_MetricUpdate HSABank_MetricUpdate
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul




set operationName="Send Audit Report to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

CXCEngine.exe HSABank_Audit HSABank_Audit
if errorlevel 1 goto ENGINEERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul



goto HSABankEND

:ENGINEERROR
set errorCode=%ERRORLEVEL%
goto HSABankERROR


:HSABankERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto HSABankEND


:HSABankEND
