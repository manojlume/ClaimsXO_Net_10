@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5FTP_SetEnv.cmd

set /a "errorCode=0"

set operationName="Decrypt Finalized Claims Files"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

if exist %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedClaims\*.pgp (
	%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedClaims\*.pgp
	move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedClaims\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\finalizedClaims\
	move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\finalizedClaims\*.txt %CXC_TPA_CXCFTP_FOLDER%\toCXC\finalizedClaims\
	if errorlevel 1 goto ERRORDECRYPTING
	echo Decrypted Finalized Claims File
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
echo Error Decrypting Finalized Claims File
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error -  Unable to decrypt Finalized Claims file" -m "Error Decrypting Finalized Claims file" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
cd %CXC_TPA_APP_FOLDER% 


