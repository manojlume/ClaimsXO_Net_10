@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Beginning Decrypt Files" -m "Beginning Decrypt Files" !CXC_SMTP_CONN_STRING!
call HSABFTP_Decrypt_Eligibility.cmd
call HSABFTP_DeleteAllButOne_Eligibility.cmd



echo Decrypting Claim Files...
set operationName="Decrypt Claim Files"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

for /F "tokens=*" %%i in (%CXC_APP_FOLDER%/HSABFTP_CXCFTP_Folders.txt) do (  
	if exist %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.pgp (
		%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_HSAB_GPG_PASSWORD%  %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.pgp  
		if errorlevel 1 goto ERRORDECRYPTING
		echo Decrypted %%i Claim Files successfully
		if exist %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.csv ( 
			move /Y %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.csv %CXC_HSAB_CXCFTP_FOLDER%\toCXC\claims\%%i\
		)
		move /Y %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.txt %CXC_HSAB_CXCFTP_FOLDER%\toCXC\claims\%%i\
		move /Y %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.pgp %CXC_HSAB_CXCARCHIVE_FOLDER%\encrypted\in\claims\%%i\

	)
)

set /a claimFeedsCounter=0
set carrierNames=

for /f "tokens=*" %%i in ('dir /b /a:d "%CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims" ^| findstr /i /v /b "ZZ"') do (
	for %%j in ("%CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.pgp") do (
		set /a claimFeedsCounter=claimFeedsCounter+1
		set carrierNames=!carrierNames! %%i
	)
)

echo %claimFeedsCounter% HSAB Claim Files are not decrypted"

if %claimFeedsCounter% gtr 0 (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - !claimFeedsCounter! HSAB Claim Files not decrypted" -m "!claimFeedsCounter! HSAB Claim Files not decrypted for !carrierNames!" !CXC_SMTP_CONN_STRING! 
)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Decrypted Feeds" -m "Decrypted Feeds" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORDECRYPTING
set errorCode=%ERRORLEVEL%
echo Error Decrypting Claim Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Unable to decrypt Claim Files" -m "Error Decrypting Claim Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
cd %CXC_TPA_APP_FOLDER% 




