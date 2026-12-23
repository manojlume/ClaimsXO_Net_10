@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexExtractPortal_SetEnv.cmd

set operationName="Restart Portal"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlexExtract_Insert_OperationState.sql > nul

%windir%\system32\inetsrv\appcmd stop site "dummyWebsiteName"
%windir%\system32\inetsrv\appcmd set config "dummyWebsiteName" -section:appSettings /[key='SiteDown'].value:"false"
rem %windir%\system32\inetsrv\appcmd recycle apppool /apppool.name: claimXOSubstantiation
%windir%\system32\inetsrv\appcmd start site "dummyWebsiteName"
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: DataExtract Portal available" -m "XOWebForSubstantiation Portal is now available" !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlexExtract_Insert_OperationState.sql > nul

goto PAYFLEXEND 

:PAYFLEXEND