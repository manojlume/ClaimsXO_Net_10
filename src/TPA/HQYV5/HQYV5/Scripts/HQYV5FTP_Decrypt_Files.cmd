@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5FTP_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Decrypt Files" -m "Beginning Decrypt Files" !CXC_SMTP_CONN_STRING!

call HQYV5FTP_Decrypt_Eligibility.cmd

call HQYV5FTP_Decrypt_Transactions.cmd

call HQYV5FTP_Decrypt_FinalizedClaims.cmd

call HQYV5FTP_Decrypt_FinalizedTransactions.cmd

set operationName="Decrypt Claim Files"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

if exist %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\claims\*.pgp (
	%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\claims\*.pgp  
	if errorlevel 1 goto ERRORDECRYPTING
	
	move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\claims\*.txt %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\
	move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\claims\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\claims\
)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Decrypted and Unzipped Feeds" -m "Decrypted and Unzipped Feeds" !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORDECRYPTING
set errorCode=%ERRORLEVEL%
echo Error Decrypting and Unzipping Claim Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to decrypt Claim Files" -m "Error Decrypting Claim Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
cd %CXC_TPA_APP_FOLDER% 




