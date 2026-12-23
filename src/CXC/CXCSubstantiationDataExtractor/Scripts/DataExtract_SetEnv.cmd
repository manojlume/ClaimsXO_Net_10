@echo off
rem Leave this commented out always. Otherwise each time SetEnv is called, the variables are only available in SetEnv because ENDLOCAL is implied at the end of the script.
rem setlocal enableextensions enabledelayedexpansion

rem configurable variables section
set CXC_ENV_NAME=${DbExtractEnvName}
set TPAID=${DbExtractTPAID}

rem DB related variables
set CXCHOST=${DbExtractCXCHOST}
set CXCDB=${DbExtractCXCDB}
set CXCDBFORPORTAL=${DbExtractCXCDBFORPORTAL}
set CXCDBFORLOGGINGSTATUS=%CXCDBFORPORTAL%
set CXCDB_UID_ENCRYPTED=${CXCDBUserIdEncrypted}
set CXCDB_PASSWORD_ENCRYPTED=${CXCDBPasswordEncrypted}
set CXCDB_INTEGRATED_SECURITY=${CXCDBintegratedSecurity}
set CXC_DB_IN_RDS=${CXCDBinRDS}

rem Workflow Alerts
set CXC_FROM_EMAIL_ADDRESS=dummy
set CXC_TO_EMAIL_ADDRESS=${DbExtractCXCToEmailAddress}

set CXC_SENDEMAIL_EXE_WITH_PATH=.\CXC.Utils.SendEmail.exe


set CXC_DB_DRIVE=${CXCDBDrive}
set CXC_DB_BACKUP_DRIVE=${CXCDBBackupDrive}
set CXC_DB_BACKUP_FOLDER=${CXCDBBackupFolder}
set CXC_DB_DATA_FOLDER=${CXCDBDataFolder}
set CXC_DB_BACKUP_ZIP_FOLDER=${CXCDBBackupZipFolder}

set CXC_DB_S3_BUCKET=${CXCDBS3Bucket}
set CXC_RAR_EXE_WITH_PATH=${CXCRARExeWithPath}

set AWS_EXE_WITH_PATH=${CXCAWSExeWithPath}



rem Purge Related Variables
set CXC_PURGE_DATA=false
set CXC_PURGE_YEAR=2016
set CXC_PURGE_BATCH_SIZE=2000000

set CXC_DELETE_YEARS_PRIOR=${CXCDeleteYearsPrior}


rem Non-configurable variables section 
rem Job Status related variables
set CXC_CONST_OPERATION_STATE_STARTED=Started
set CXC_CONST_OPERATION_STATE_COMPLETED=Completed
set CXC_CONST_OPERATION_STATE_FAILED=Failed

set "CXC_SQL_CMD_CONN_STRING= -E -S %CXCHOST% -d %CXCDBFORPORTAL% "
set "CXC_DB_BACKUP_OPTIONS= INIT, COMPRESSION, STATS=10 "

rem Set this variable outside the loop because if it is kept inside the if loop, it creates a syntax error.
set CXC_TEMP_FOLDER=temp
set tempFileNameWithPath=%CXC_TEMP_FOLDER%\tempfile.txt


set CXC_SMTP_CONN_STRING=dummy

if /I "%CXCDB_INTEGRATED_SECURITY%"=="false" (

	rem Decrypting DB UserId and Password
	del /f !tempFileNameWithPath!
	echo %CXCDB_UID_ENCRYPTED% | DecryptStdOut > !tempFileNameWithPath!
	set /p cxcDbUid=< !tempFileNameWithPath!

	del /f !tempFileNameWithPath!
	echo %CXCDB_PASSWORD_ENCRYPTED% | DecryptStdOut > !tempFileNameWithPath!
	set /p cxcDbPassword=< !tempFileNameWithPath!

	rem Generating connection string for DB
	set "CXC_SQL_CMD_CONN_STRING= -S %CXCHOST% -d %CXCDBFORPORTAL% -U !cxcDbUid! -P !cxcDbPassword! "
)


if /I "%CXC_DB_IN_RDS%"=="false" (
	set "CXC_DB_BACKUP_OPTIONS= INIT, STATS=10 "
)

goto DATAEXTRACTEND



:DATAEXTRACTEND


