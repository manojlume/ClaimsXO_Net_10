@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexFTP_SetEnv.cmd

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Zip and Encrypt Files" -m "Beginning Zip and Encrypt Files" !CXC_SMTP_CONN_STRING!


set /a claimFeedsCounter=0
set carrierNames=

for /f "tokens=*" %%i in ('dir /b /a:d "%CXC_TPA_CXCFTP_FOLDER%\toCXC\claims" ^| findstr /i /v /b "ZZ"') do (
	for %%j in ("%CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\*.psv") do (
		set /a claimFeedsCounter=claimFeedsCounter+1
		set carrierNames=!carrierNames! %%i
	)
)

echo %claimFeedsCounter% %TPA_ID% Claim Files are not processed"

if %claimFeedsCounter% gtr 0 (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - !claimFeedsCounter! %TPA_ID% Claim Files not processed" -m !claimFeedsCounter! %TPA_ID% Claim Files not processed for !carrierNames! !CXC_SMTP_CONN_STRING! 
)


call PayFlexFTP_ZipAndEncrypt_SubstantiatedTransactions.cmd

call PayFlexFTP_ZipAndEncrypt_ManualFiles.cmd
