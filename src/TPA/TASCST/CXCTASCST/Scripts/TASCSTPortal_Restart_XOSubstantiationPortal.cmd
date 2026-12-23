@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call TASCSTFTP_SetEnv.cmd

set operationName="Restart Portal"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i TASCST_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR


%windir%\system32\inetsrv\appcmd stop site "%CXC_PORTAL_WEBSITE_NAME%"

set "search=  "SiteDown": true,"
set "replace=  "SiteDown": false,"
del /f !tempFileNameWithPath!
(
	for /f "delims=" %%i in ('findstr /N "^" "%CXC_TPA_PORTALAPP_FOLDER%\appsettings.json"') do (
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


%windir%\system32\inetsrv\appcmd start site "%CXC_PORTAL_WEBSITE_NAME%"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: XOWebForSubstantiation Portal available" -m "XOWebForSubstantiation Portal is now available" !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i TASCST_Insert_OperationState.sql > nul

goto TPAEND 


:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:ERRORUPDATINGAPPSETTINGS
echo Error updating SiteDown appsetting to False
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to modify %TPA_ID% Portal AppSettings" -m "Error updating SiteDown appsetting to True" !CXC_SMTP_CONN_STRING!
goto TPAEND

:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i TASCST_Insert_OperationState.sql > nul
goto TPAEND 

:TPAEND