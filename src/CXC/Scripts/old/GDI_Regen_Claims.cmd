
Call SetEnv.cmd


set OPERATION_NAME="Regeneration - Insert Eligiblity"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

CXCEngine.exe GDI_RegenFilterIns GDI_RegenFilterIns

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



set OPERATION_NAME="Regeneration - Reset Claims"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

CXCEngine.exe GDI_PrepareClaimForReGen GDI_PrepareClaimForReGen

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



set OPERATION_NAME="Regeneration - Generate LH1 Claim Files"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

CXCEngine.exe GDI_ClaimReGen GDI_ClaimReGen

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul



set OPERATION_NAME="Regeneration - Send Audit Report to TPA"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Insert_OperationState.sql > nul

CXCEngine.exe GDI_AuditForRegen GDI_AuditForRegen

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Insert_OperationState.sql > nul

goto GDIEND


:GDIERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%OPERATION_NAME% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_FAILED% -i Insert_OperationState.sql > nul
goto GDIEND


:GDIEND

