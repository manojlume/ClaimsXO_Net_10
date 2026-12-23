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
set CXC_TPA_PORTALAPP_FOLDER=${CXCPortalAppFolderLocation}

rem Workflow Alerts
set CXC_FROM_EMAIL_ADDRESS=dummy
set CXC_TO_EMAIL_ADDRESS=${CXCToEmailAddress}

set CXC_TPA_FTP_CONNECTION=${CXCTPAFTPConnection}

set CXC_GPG_PASSWORD_ENCRYPTED=${CXCGPGPasswordEncrypted}
set CXC_GPG_CURRENT_RECIPIENT=${CXCGPGCurrentRecipient}


set CXC_TPA_APP_FOLDER=${CXCTPAAppFolder}
set CXC_TPA_CXCFTP_FOLDER=${CXCTPACXCFTPFolder}
set CXC_TPA_CXCARCHIVE_FOLDER=${CXCTPACXCArchiveFolder}

set CXC_SENDEMAIL_EXE_WITH_PATH=%CXC_TPA_APP_FOLDER%\CXC.Utils.SendEmail.exe
set CXC_WINSCP_COM_WITH_PATH=${CXCWinscpComWithPath}
set CXC_7ZIP_EXE_WITH_PATH=${CXC7ZIPExeWithPath}
set CXC_GPG_EXE_WITH_PATH=${CXCGPGExeWithPath}
set CXC_S3_BUCKET=${CXCS3Bucket}





rem Non-configurable variables section 
rem Job related variables
set CXC_CONST_OPERATION_STATE_STARTED=Started
set CXC_CONST_OPERATION_STATE_COMPLETED=Completed
set CXC_CONST_OPERATION_STATE_FAILED=Failed


set CXC_TEMP_FOLDER=temp
set tempFileNameWithPath=%CXC_TEMP_FOLDER%\tempfile.txt



set CXC_SMTP_CONN_STRING=dummy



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