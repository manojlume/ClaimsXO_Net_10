@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"

set operationName="Decrypt Eligibility File"

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

if not exist %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp goto NOELIGIBILITY
%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_HSAB_GPG_PASSWORD%  %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp
if errorlevel 1 goto ERRORDECRYPTING
echo Decrypted Eligibility Filter
move /Y %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.csv %CXC_HSAB_CXCFTP_FOLDER%\toCXC\xofilter\
move /Y %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp %CXC_HSAB_CXCARCHIVE_FOLDER%\encrypted\in\xofilter\
echo Archived Eligibility Filter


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



:ERRORDECRYPTING
set errorCode=%ERRORLEVEL%
echo Error Decrypting Eligibility Filter
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Unable to decrypt Filter" -m "Error Decrypting Filter" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_TPA_APP_FOLDER% 



