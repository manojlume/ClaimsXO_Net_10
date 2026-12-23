@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"

set operationName="Delete All But One Eligibility Filter"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

if not exist %CXC_HSAB_CXCFTP_FOLDER%\toCXC\xofilter\HSAB_202162_STDELIG_*.csv gotoHSAB NOELIGIBILITY

for /f "skip=1 eol=: delims=" %%F in ('dir /b /o-d %CXC_HSAB_CXCFTP_FOLDER%\toCXC\xofilter\HSAB_202162_STDELIG_*.csv' ) do @del "%CXC_HSAB_CXCFTP_FOLDER%\toCXC\xofilter\%%F"
if errorlevel 1 goto ERRORDELETING
echo deleted all but latest eligibility
echo Eligibility File retained: 
dir /b %CXC_HSAB_CXCFTP_FOLDER%\toCXC\xofilter 


sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:NOELIGIBILITY
set errorCode=%ERRORLEVEL%
echo Eligibility File is missing
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Eligibility File is missing" -m "Eligibility File is missing" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORDELETING
set errorCode=%ERRORLEVEL%
echo Error Deleting Filters
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Unable to delete Eligibility Filters" -m "Error deleting Eligibility Filters" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING!-v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_TPA_APP_FOLDER% 
