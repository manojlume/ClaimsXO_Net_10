@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5FTP_SetEnv.cmd

set /a "errorCode=0"

set operationName="Decrypt Finalized Transaction Files"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR


if exist %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedTransactions\*.pgp (
	%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedTransactions\*.pgp
	move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedTransactions\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\finalizedTransactions\
	move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedTransactions\*.txt %CXC_TPA_CXCFTP_FOLDER%\toCXC\finalizedTransactions\
	if errorlevel 1 goto ERRORDECRYPTING
	echo Decrypted Finalized Transactions File
)

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND

:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORDECRYPTING
set errorCode=%ERRORLEVEL%
echo Error Decrypting Finalized Transactions File
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error -  Unable to decrypt Finalized Transactions file" -m "Error Decrypting Finalized Transactions file" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
cd %CXC_TPA_APP_FOLDER% 


