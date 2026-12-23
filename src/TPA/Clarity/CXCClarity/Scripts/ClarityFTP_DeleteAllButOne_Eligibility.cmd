@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call ClarityFTP_SetEnv.cmd

set /a "errorCode=0"

set operationName="Delete All But One Eligibility Filter and Employer Plan Filter"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Clarity_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

if not exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\Clarity_CXC_Accounts_*.csv goto NOELIGIBILITY

for /f "skip=1 eol=: delims=" %%F in ('dir /b /o-d %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\Clarity_CXC_Accounts_*.csv') do @del "%CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\%%F"
echo deleted all but latest eligibility

for /f "skip=1 eol=: delims=" %%F in ('dir /b /o-d %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\BENEFL_EMPR_PLANS_*.csv') do @del "%CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\%%F"
echo deleted all but latest Employer Plan Filter

if errorlevel 1 goto ERRORDELETING
echo Deleted All But Latest Eligibility Filter and Employer Plan Filter

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Clarity_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:NOELIGIBILITY
set errorCode=%ERRORLEVEL%
echo Eligibility File is missing
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Eligibility File is missing" -m "Eligibility File is missing" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORDELETING
set errorCode=%ERRORLEVEL%
echo Error Deleting Filters
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to delete Eligibility Filters" -m "Error deleting Eligibility Filters" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i Clarity_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_TPA_APP_FOLDER% 
