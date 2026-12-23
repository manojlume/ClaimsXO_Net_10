@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexFTP_SetEnv.cmd

set /a "errorCode=0"

set operationName="Decrypt and Unzip Transaction Files"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

if not exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\PF_TRA_*.gz.pgp goto NOTRANSACTION
%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\*.pgp
if errorlevel 1 goto ERRORDECRYPTING
echo Decrypted Transactions file


%CXC_7ZIP_EXE_WITH_PATH% x -o%CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\   %CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\*.gz
if errorlevel 1 goto ERRORUNZIPPING
echo Unzipped Transactions file
del %CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\*.gz
move /Y %CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\transactions\
echo Archived Transactions file

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:NOTRANSACTION
set errorCode=%ERRORLEVEL%
echo Transaction File is missing
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Transaction File is missing" -m "Transaction File is missing" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:ERRORDECRYPTING
set errorCode=%ERRORLEVEL%
echo Error Decrypting Transactions File
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error -  Unable to decrypt Transactions file" -m "Error Decrypting Transactions file" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORUNZIPPING
set errorCode=%ERRORLEVEL%
echo Error Unzipping Transactions File
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to unzip Transactions file" -m "Error Unzipping Transactions file" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
cd %CXC_TPA_APP_FOLDER% 


