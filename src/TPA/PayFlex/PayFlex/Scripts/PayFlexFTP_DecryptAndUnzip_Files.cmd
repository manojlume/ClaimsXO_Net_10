@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexFTP_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Decrypt Files" -m "Beginning Decrypt Files" !CXC_SMTP_CONN_STRING!

call PayFlexFTP_DecryptAndUnzip_Eligibility.cmd

call PayFlexFTP_DecryptAndUnzip_Transactions.cmd

set operationName="Decrypt and Unzip Claim Files"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

for /F "tokens=*" %%i in (%CXC_TPA_APP_FOLDER%/PayFlexFTP_CXCFTP_Folders.txt) do (  
	if exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\encrypted\*.pgp (
		%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\encrypted\*.pgp  
		if errorlevel 1 goto ERRORDECRYPTING
		
		move /Y %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\encrypted\*.psv %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\
		move /Y %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\encrypted\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\claims\%%i\
		
		if %%i equ ANTHEM (
			for %%a in (%CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\ANTHEM\*.psv) do (
				set "newline=findstr /R /N "^^" %%a | find /C ":""
				for /f %%b in ('!newline!') do set linecount=%%b
				if !linecount! equ 1 (
					move /Y %%a %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\ANTHEM\summary\
				)
			)
			
		)		
	)
)

set /a claimFeedsCounter=0
set carrierNames=

for /f "tokens=*" %%i in ('dir /b /a:d "%CXC_TPA_CXCFTP_FOLDER%\toCXC\claims" ^| findstr /i /v /b "ZZ"') do (
	for %%j in ("%CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\encrypted\*.pgp") do (
		set /a claimFeedsCounter=claimFeedsCounter+1
		set carrierNames=!carrierNames! %%i
	)
)

echo %claimFeedsCounter% %TPA_ID% Claim Files are not decrypted"

if %claimFeedsCounter% gtr 0 (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - !claimFeedsCounter! %TPA_ID% Claim Files not decrypted" -m !claimFeedsCounter! %TPA_ID% Claim Files not decrypted for !carrierNames! !CXC_SMTP_CONN_STRING! 
)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Decrypted and Unzipped Feeds" -m "Decrypted and Unzipped Feeds" !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul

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
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
cd %CXC_TPA_APP_FOLDER% 




