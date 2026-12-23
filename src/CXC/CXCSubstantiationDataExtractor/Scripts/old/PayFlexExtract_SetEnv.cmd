@echo off
rem Leave this commented out always. Otherwise each time SetEnv is called, the variables are only available in SetEnv because ENDLOCAL is implied at the end of the script.
rem setlocal enableextensions enabledelayedexpansion

rem configurable variables section
set CXC_ENV_NAME=QADBX
set CXC_SIMULATE_PROD_WORKFLOW=false

rem DB related variables
set CXCHOST=dummy
set CXCDB=dummy
set CXCDBFORPORTAL=dummy
set CXCDBFORLOGGINGSTATUS=%CXCDBFORPORTAL%
set CXCDB_LOGICAL_LOGFILENAME=dummy
set CXCDBFORPORTAL_LOGICAL_LOGFILENAME=%CXCDBFORPORTAL%_log

rem Workflow Alerts
set CXC_FROM_EMAIL_ADDRESS=alertsqa@cxcnetwork.com
set CXC_TO_EMAIL_ADDRESS=alertsqa@cxcnetwork.com


rem State Params
set CXC_CXC_EMAIL_ADDRESS_IN_STATEPARAMS=alertsqa@cxcnetwork.com
set CXC_PAYFLEX_EMAIL_ADDRESSES_IN_STATEPARAMS=alertsqa@cxcnetwork.com
set CXC_RESET_TXNS_IN_STATEPARAMS=True
set CXC_NORESET_TXNS_IN_STATEPARAMS=False


set CXC_DB_DRIVE=dummy
set CXC_DB_BACKUP_DRIVE=dummy
set CXC_DB_BACKUP_FOLDER=dummy
set CXC_DB_DATA_FOLDER=dummy
set CXC_DB_BACKUP_ZIP_FOLDER=dummy


set CXC_RAR_EXE_WITH_PATH=D:\bin\WinRAR\Rar.exe
set CXC_SENDEMAIL_EXE_WITH_PATH="D:\bin\sendEmail.exe"


rem Set these variables if simulating prod workflow
set CXC_PAYFLEX_STATEPARAMS_FILENAME_WITH_PATH="PayFlex\config\StateParams.xml"
set CXC_PAYFLEX_STATEPARAMS_TEMPLATE_FILENAME_WITH_PATH="PayFlex\config\StateParamsTemplate.xml"
set CXC_DB_S3_BUCKET=dummy
set CXC_PROD_UID_ENCRYPTED=dummy
set CXC_PROD_PASSWORD_ENCRYPTED=dummy
set CXC_PROD_WORKAREA_URL=dummy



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


set CXC_REQUIRED_FREE_DISKSPACE_FOR_DB=60
set CXC_REQUIRED_FREE_DISKSPACE_FOR_DB_BACKUP=400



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
	rem if not exist %CXC_PAYFLEX_STATEPARAMS_TEMPLATE_FILENAME_WITH_PATH% goto STATEPARAMSTEMPLATENOTFOUND
	rem copy /Y %CXC_PAYFLEX_STATEPARAMS_TEMPLATE_FILENAME_WITH_PATH%  %CXC_PAYFLEX_STATEPARAMS_FILENAME_WITH_PATH% > nul
	rem echo StateParams.xml created from template
	
	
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

goto PAYFLEXEND



:STATEPARAMSTEMPLATENOTFOUND
echo StateParams Template not found
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: StateParams Template not found" -m "StateParams Template not found" !CXC_SMTP_CONN_STRING!
goto PAYFLEXEND 		


:PAYFLEXEND


