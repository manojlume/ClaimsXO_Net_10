@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5FTP_SetEnv.cmd

set operationName="Stop Portal"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

set "search=  "SiteDown": false,"
set "replace=  "SiteDown": true,"
del /f !tempFileNameWithPath!
(
	for /f "delims=" %%i in ('findstr /N "^" "%CXC_TPA_PORTALAPP_FOLDER%\appsettings.json"') do (
		rem setlocal enabledelayedexpansion
		set line=%%i
		set lineAfterRemovingNumberAndColon=!line:*:=!
				
		if "!lineAfterRemovingNumberAndColon!" equ "" (echo.) else ( 
		if "!lineAfterRemovingNumberAndColon!" equ "%search%" ( echo !replace!) else (echo !lineAfterRemovingNumberAndColon!)
		)
    )
)  > !tempFileNameWithPath!

if not exist !tempFileNameWithPath! goto ERRORUPDATINGAPPSETTINGS
for /f %%i in ("!tempFileNameWithPath!") do if %%~zi==0 goto ERRORUPDATINGAPPSETTINGS
move /Y !tempFileNameWithPath! !CXC_TPA_PORTALAPP_FOLDER!\appsettings.json

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: XOWebForSubstantiation Portal made unavailable" -m "Restoring Database. XOWebForSubstantiation Portal is unavailable." !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND

:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORUPDATINGAPPSETTINGS
echo Error updating SiteDown appsetting to True
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to modify %TPA_ID% Portal AppSettings" -m "Error updating SiteDown appsetting to True" !CXC_SMTP_CONN_STRING!
goto TPAEND

													
:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND 

:TPAEND