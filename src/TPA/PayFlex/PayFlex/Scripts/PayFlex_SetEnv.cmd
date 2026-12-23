@echo off
rem Leave this commented out always. Otherwise each time SetEnv is called, the variables are only available in SetEnv because ENDLOCAL is implied at the end of the script.
rem setlocal enableextensions enabledelayedexpansion

rem configurable variables section
set CXC_ENV_NAME=${CXCEnvName}
set CXC_SIMULATE_PROD_WORKFLOW=${CXCSimulateProdWorkflow}
set TPA_ID=${TPAId}

rem DB related variables
set CXCHOST=${CXCHost}
set CXCDB=${CXCDB}
set CXCDBFORPORTAL=${CXCDBForPortal}
set CXCDBFORLOGGINGSTATUS=%CXCDBFORPORTAL%
set CXCDB_LOGICAL_LOGFILENAME=%CXCDB%_log

rem Workflow Alerts
set CXC_FROM_EMAIL_ADDRESS=${CXCFromEmailAddress}
set CXC_TO_EMAIL_ADDRESS=${CXCToEmailAddress}


rem State Params
set CXC_CXC_EMAIL_ADDRESS_IN_STATEPARAMS=${CXCEmailAddressInStateParams}
set CXC_TPA_EMAIL_ADDRESSES_IN_STATEPARAMS=${CXCTPAEmailAddressInStateParams}
set CXC_RESET_TXNS_IN_STATEPARAMS=${CXCResetTransactionInStateParams}
set CXC_NORESET_TXNS_IN_STATEPARAMS=${CXCNoResetTransactionInStateParams}


set CXC_DB_DRIVE="${CXCDBDrive}"
set CXC_DB_BACKUP_DRIVE="${CXCDBBackupDrive}"
set CXC_DB_BACKUP_FOLDER=${CXCDBBackupFolder}
set CXC_DB_DATA_FOLDER=${CXCDBDataFolder}
set CXC_DB_BACKUP_ZIP_FOLDER=${CXCDBBackupZipFolder}


set CXC_RAR_EXE_WITH_PATH=${CXCRARExeWithPath}
set CXC_SENDEMAIL_EXE_WITH_PATH="${CXCSendEmailExeWithPath}"


rem Set these variables if simulating prod workflow
set CXC_TPA_STATEPARAMS_FILENAME_WITH_PATH="${CXCTPAStateParamsFileNameWithPath}"
set CXC_TPA_STATEPARAMS_TEMPLATE_FILENAME_WITH_PATH="${CXCTPAStateParamsTemplateFileNameWithPath}"
set CXC_DB_S3_BUCKET=${CXCDBS3Bucket}
set CXC_PROD_UID_ENCRYPTED=${CXCProductionUserIdEncrypted}
set CXC_PROD_PASSWORD_ENCRYPTED=${CXCProductionPasswordEncrypted}
set CXC_PROD_WORKAREA_URL=${CXCProductionWorkareaURL}



rem These variables change less frequently
rem SMTP related variables
set CXC_SMTP_SERVER=email-smtp.us-east-1.amazonaws.com
set CXC_SMTP_PORT=587
set CXC_SMTP_UID_ENCRYPTED=5LyXKczUvb2xv2vakTY8pmzIR2zKY/kBtNW5Z0TbpME=
set CXC_SMTP_PASSWORD_ENCRYPTED=u2AYXBW3uOmQZuKgZLqfRMXUJfnd3CfJIeYbYgGOj5K+9v17Y5Wq+f4jZaA7MmTN


rem Purge Related Variables
set CXC_PURGE_DATA=false
set CXC_PURGE_YEAR=2016
set CXC_PURGE_BATCH_SIZE=2000000


set CXC_REQUIRED_FREE_DISKSPACE_FOR_DB=${CXCRequiredFreeDiskSpaceForDB}
set CXC_REQUIRED_FREE_DISKSPACE_FOR_DB_BACKUP=${CXCRequiredFreeDiskSpaceForDBBackup}



rem Non-configurable variables section 
rem Job Status related variables
set CXC_CONST_OPERATION_STATE_STARTED=Started
set CXC_CONST_OPERATION_STATE_COMPLETED=Completed
set CXC_CONST_OPERATION_STATE_FAILED=Failed

set "CXC_SQL_CMD_CONN_STRING= -E -S %CXCHOST% -d %CXCDB% "

rem Set this variable outside the loop because if it is kept inside the if loop, it creates a syntax error.
set CXC_TEMP_FOLDER=temp
set tempFileNameWithPath=%CXC_TEMP_FOLDER%\tempfile.txt


rem Generating connection string for smtp email
del /f %tempFileNameWithPath%
echo %CXC_SMTP_UID_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
set /p cxcSMTPUid=< %tempFileNameWithPath%


del /f %tempFileNameWithPath%
echo %CXC_SMTP_PASSWORD_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
set /p cxcSMTPPassword=< %tempFileNameWithPath%

set "CXC_SMTP_CONN_STRING= -s %CXC_SMTP_SERVER%:%CXC_SMTP_PORT% -xu !cxcSMTPUid! -xp !cxcSMTPPassword! -o tls=yes "



if "%CXC_SIMULATE_PROD_WORKFLOW%"=="true" (
	if not exist %CXC_TPA_STATEPARAMS_TEMPLATE_FILENAME_WITH_PATH% goto STATEPARAMSTEMPLATENOTFOUND
	copy /Y %CXC_TPA_STATEPARAMS_TEMPLATE_FILENAME_WITH_PATH%  %CXC_TPA_STATEPARAMS_FILENAME_WITH_PATH% > nul
	echo StateParams.xml created from template
	
	
	if not exist Z:\ (
		setlocal enabledelayedexpansion
		rem Decrypting PROD box UserId and Password
		del /f %tempFileNameWithPath%
		echo %CXC_PROD_UID_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
		set /p cxcProdUid=< %tempFileNameWithPath%
	
		
		del /f %tempFileNameWithPath%
		echo %CXC_PROD_PASSWORD_ENCRYPTED% | DecryptStdOut > %tempFileNameWithPath%
		set /p cxcProdPassword=< %tempFileNameWithPath%
		
		net use Z: %CXC_PROD_WORKAREA_URL% /user:!cxcProdUid! !cxcProdPassword!
		endlocal
	)
)

goto TPAEND



:STATEPARAMSTEMPLATENOTFOUND
echo StateParams Template not found
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: StateParams Template not found" -m "StateParams Template not found" !CXC_SMTP_CONN_STRING!
goto TPAEND 		


:TPAEND

