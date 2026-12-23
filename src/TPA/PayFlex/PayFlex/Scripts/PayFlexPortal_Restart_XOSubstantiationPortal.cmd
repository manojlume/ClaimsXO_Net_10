@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexFTP_SetEnv.cmd

set operationName="Restart Portal"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%windir%\system32\inetsrv\appcmd stop site "%CXC_PORTAL_WEBSITE_NAME%"
%windir%\system32\inetsrv\appcmd set config "%CXC_PORTAL_WEBSITE_NAME%" -section:appSettings /[key='SiteDown'].value:"false"
rem %windir%\system32\inetsrv\appcmd recycle apppool /apppool.name: claimXOSubstantiation
%windir%\system32\inetsrv\appcmd start site "%CXC_PORTAL_WEBSITE_NAME%"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: XOWebForSubstantiation Portal available" -m "XOWebForSubstantiation Portal is now available" !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND 

:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND