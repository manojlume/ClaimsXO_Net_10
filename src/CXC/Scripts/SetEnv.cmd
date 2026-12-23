@echo off
rem Leave this commented out always. Otherwise each time SetEnv is called, the variables are only available in SetEnv because ENDLOCAL is implied at the end of the script.
rem setlocal enableextensions enabledelayedexpansion

rem Configurable variables section
set CXC_ENV_NAME=${CXCEnvName}
set CXC_SIMULATE_PROD_WORKFLOW=${CXCSimulateProdWorkflow}


rem DB related 
set CXCHOST=${CXCHost}
set CXCDB=${CXCDB}
set CXCDBFORLOGGINGSTATUS=%CXCDB%
set CXCDB_LOGICAL_LOGFILENAME=%CXCDB%_log
set CXCDB_UID_ENCRYPTED=${CXCDBUserIdEncrypted}
set CXCDB_PASSWORD_ENCRYPTED=${CXCDBPasswordEncrypted}

rem email addresses
set CXC_FROM_EMAIL_ADDRESS=dummy
set CXC_TO_EMAIL_ADDRESS=${CXCToEmailAddress}

rem FTP connections
set CXC_PRIMEPAY_FTP_CONNECTION=${CXCPrimePayFTPConnection}
set CXC_HSAB_FTP_CONNECTION=${CXCHSABFTPConnection}
set CXC_HSAB_FTP_PASSPHRASE_ENCRYPTED=${CXCHSABFTPPassphraseEncrypted}
set CXC_GDI_FTP_CONNECTION=${CXCGDIFTPConnection}
set CXC_GDI_FTP_PASSPHRASE_ENCRYPTED=${CXCGDIFTPPassphraseEncrypted}
set CXC_ELEVATE_FTP_CONNECTION=${CXCELEVATEFTPConnection}

rem Map Network Drive variables
set CXC_MAPPED_DRIVE_LETTER=${CXCMappedDriveLetter}
set CXC_MAPPED_DRIVE_SHARE=${CXCMappedDriveShare}
set CXC_MAPPED_DRIVE_UID_ENCRYPTED=${CXCMappedDriveUserIdEncrypted}
set CXC_MAPPED_DRIVE_PASSWORD_ENCRYPTED=${CXCMappedDrivePasswordEncrypted}

rem application and workarea folders
set CXC_APP_FOLDER=${CXCAppFolder}
set CXC_PRIMEPAY_CXCFTP_FOLDER=${CXCPrimePayCXCFTPFolder}
set CXC_HSAB_CXCFTP_FOLDER=${CXCHSABCXCFTPFolder}
set CXC_HSAB_CXCARCHIVE_FOLDER=${CXCHSABCXCArchiveFolder}
set CXC_GDI_CXCFTP_FOLDER=${CXCGDICXCFTPFolder}
set CXC_ELEVATE_CXCFTP_FOLDER=${CXCELEVATECXCFTPFolder}

rem tools/utilities path
set CXC_WINSCP_COM_WITH_PATH=${CXCWinscpComWithPath}
set CXC_SENDEMAIL_EXE_WITH_PATH=%CXC_APP_FOLDER%\CXC.Utils.SendEmail.exe
set CXC_GPG_EXE_WITH_PATH=${CXCGPGExeWithPath}

rem PGP related 
set CXC_HSAB_GPG_PASSWORD_ENCRYPTED=${CXCHSABGPGPasswordEncrypted}
set CXC_HSAB_GPG_CURRENT_RECIPIENT=${CXCHSABGPGCurrentRecipient}


rem Non-configurable variables section 
rem Job Status related 
set CXC_CONST_OPERATION_STATE_STARTED=Started
set CXC_CONST_OPERATION_STATE_COMPLETED=Completed
set CXC_CONST_OPERATION_STATE_FAILED=Failed
set "CXC_SQLCMD_TLS_SWITCHES=-N"

set "CXC_SQL_CMD_CONN_STRING= -E -S %CXCHOST% -d %CXCDB% "
set "CXC_EMAIL_SUBJECT_PREFIX=ClaimsXO%CXC_ENV_NAME%"
set CXC_TEMP_FOLDER=temp
set tempFileNameWithPath=%CXC_TEMP_FOLDER%\tempfile.txt



set CXC_SMTP_CONN_STRING=dummy



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (

	rem Decrypting DB UserId and Password
	del /f !tempFileNameWithPath!
	echo %CXCDB_UID_ENCRYPTED% | DecryptStdOut > !tempFileNameWithPath!
	set /p cxcDbUid=< !tempFileNameWithPath!

	del /f !tempFileNameWithPath!
	echo %CXCDB_PASSWORD_ENCRYPTED% | DecryptStdOut > !tempFileNameWithPath!
	set /p cxcDbPassword=< !tempFileNameWithPath!

	rem Generating connection string for DB
	set "CXC_SQL_CMD_CONN_STRING= -S %CXCHOST% -d %CXCDB% -U !cxcDbUid! -P !cxcDbPassword! %CXC_SQLCMD_TLS_SWITCHES% "
	
	rem Decrypting HSAB PGP Password
	del /f %tempFileNameWithPath%
	echo %CXC_HSAB_GPG_PASSWORD_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
	set /p CXC_HSAB_GPG_PASSWORD=< %tempFileNameWithPath%
	
	rem Decrypting CXC Map Drive credentials
	del /f %tempFileNameWithPath%
	echo %CXC_MAPPED_DRIVE_UID_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
	set /p cxcMappedDriveUid=< %tempFileNameWithPath%

	del /f %tempFileNameWithPath%
	echo %CXC_MAPPED_DRIVE_PASSWORD_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
	set /p cxcMappedDrivePassword=< %tempFileNameWithPath%
	
	rem Decrypting HSAB FTP Passphrase
	del /f !tempFileNameWithPath!
	echo %CXC_HSAB_FTP_PASSPHRASE_ENCRYPTED% | DecryptStdOut > !tempFileNameWithPath!
	set /p cxcHSABFTPPassphrase=< !tempFileNameWithPath!
	
	rem Concatenate CXC_HSAB_FTP_CONNECTION and cxcHSABFTPPassphrase so that we can use it for FTP Authentication
	set CXC_HSAB_FTP_CONNECTION=!CXC_HSAB_FTP_CONNECTION! -passphrase="!cxcHSABFTPPassphrase!"

	rem Decrypting GDI FTP Passphrase
	del /f !tempFileNameWithPath!
	echo %CXC_GDI_FTP_PASSPHRASE_ENCRYPTED% | DecryptStdOut > !tempFileNameWithPath!
	set /p cxcGDIFTPPassphrase=< !tempFileNameWithPath!
	
	rem Concatenate CXC_GDI_FTP_CONNECTION and cxcGDIFTPPassphrase so that we can use it for FTP Authentication
	set CXC_GDI_FTP_CONNECTION=!CXC_GDI_FTP_CONNECTION! -passphrase="!cxcGDIFTPPassphrase!"
	
	
	call CXCMapNetworkDrives.cmd !CXC_MAPPED_DRIVE_LETTER! !CXC_MAPPED_DRIVE_SHARE! !cxcMappedDriveUid! !cxcMappedDrivePassword!
) else (
	rem -N: Encrypt connection=True (Default is True for sqlcmd)
	rem -C: Trust server certificate=True (Default is False for sqlcmd)
	rem for Prod & UAT env, connection should be encrypted and trust server certificate should be false
	rem for QA & Dev env, Generally connection should be encrypted and trust server certificate should be true
	
	set "CXC_SQLCMD_TLS_SWITCHES=-N -C"
	set "CXC_SQL_CMD_CONN_STRING= -E -S %CXCHOST% -d %CXCDB% !CXC_SQLCMD_TLS_SWITCHES! "
)

