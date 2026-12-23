@echo off
rem Leave this commented out always. Otherwise each time SetEnv is called, the variables are only available in SetEnv because ENDLOCAL is implied at the end of the script.
rem setlocal enableextensions enabledelayedexpansion

rem Configurable variables section 
set CXC_ENV_NAME=${CXCEnvName}
set TPA_ID=${TPAId}

rem DB related variables
set CXCHOST=${CXCHost}
set CXCDB=${CXCDB}
set CXCDBFORPORTAL=${CXCDBForPortal}
set CXCDBFORLOGGINGSTATUS=%CXCDBFORPORTAL%
set CXCDBFORLOGGINGSTATUS_UID_ENCRYPTED=${CXCDBForLoggingStatusUserIdEncrypted}
set CXCDBFORLOGGINGSTATUS_PASSWORD_ENCRYPTED=${CXCDBForLoggingStatusPasswordEncrypted}

rem web site related
set CXC_PORTAL_WEBSITE_NAME=${CXCPortalWebsiteName}


rem Workflow Alerts
set CXC_FROM_EMAIL_ADDRESS=${CXCFromEmailAddress}
set CXC_TO_EMAIL_ADDRESS=${CXCToEmailAddress}

set CXC_TPA_FTP_CONNECTION=${CXCTPAFTPConnection}

set CXC_GPG_PASSWORD_ENCRYPTED=${CXCGPGPasswordEncrypted}
set CXC_GPG_CURRENT_RECIPIENT=${CXCGPGCurrentRecipient}


set CXC_TPA_APP_FOLDER=${CXCTPAAppFolder}
set CXC_TPA_CXCFTP_FOLDER=${CXCTPACXCFTPFolder}
set CXC_TPA_CXCARCHIVE_FOLDER=${CXCTPACXCArchiveFolder}

set CXC_SENDEMAIL_EXE_WITH_PATH="${CXCSendEmailExeWithPathOnSecondaryTargetServer}"
set CXC_WINSCP_COM_WITH_PATH=${CXCWinscpComWithPath}
set CXC_7ZIP_EXE_WITH_PATH=${CXC7ZIPExeWithPath}
set CXC_GPG_EXE_WITH_PATH=${CXCGPGExeWithPath}
set CXC_S3_BUCKET=${CXCS3Bucket}



rem These variables change less frequently
rem SMTP related variables
set CXC_SMTP_SERVER=email-smtp.us-east-1.amazonaws.com
set CXC_SMTP_PORT=587
set CXC_SMTP_UID_ENCRYPTED=5LyXKczUvb2xv2vakTY8pmzIR2zKY/kBtNW5Z0TbpME=
set CXC_SMTP_PASSWORD_ENCRYPTED=u2AYXBW3uOmQZuKgZLqfRMXUJfnd3CfJIeYbYgGOj5K+9v17Y5Wq+f4jZaA7MmTN


rem Non-configurable variables section 
rem Job related variables
set CXC_CONST_OPERATION_STATE_STARTED=Started
set CXC_CONST_OPERATION_STATE_COMPLETED=Completed
set CXC_CONST_OPERATION_STATE_FAILED=Failed


set CXC_TEMP_FOLDER=temp
set tempFileNameWithPath=%CXC_TEMP_FOLDER%\tempfile.txt


del /f %tempFileNameWithPath%
echo %CXC_SMTP_UID_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
set /p cxcSMTPUid=< %tempFileNameWithPath%


del /f %tempFileNameWithPath%
echo %CXC_SMTP_PASSWORD_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
set /p cxcSMTPPassword=< %tempFileNameWithPath%

set "CXC_SMTP_CONN_STRING= -s %CXC_SMTP_SERVER%:%CXC_SMTP_PORT% -xu !cxcSMTPUid! -xp !cxcSMTPPassword! -o tls=yes "



rem Setting UserId and Password
del /f %tempFileNameWithPath%
echo %CXCDBFORLOGGINGSTATUS_UID_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
set /p CXCDBFORLOGGINGSTATUS_UID=< %tempFileNameWithPath%

del /f %tempFileNameWithPath%
echo %CXCDBFORLOGGINGSTATUS_PASSWORD_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
set /p CXCDBFORLOGGINGSTATUS_PASSWORD=< %tempFileNameWithPath%

del /f %tempFileNameWithPath%
echo %CXC_GPG_PASSWORD_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
set /p CXC_GPG_PASSWORD=< %tempFileNameWithPath%