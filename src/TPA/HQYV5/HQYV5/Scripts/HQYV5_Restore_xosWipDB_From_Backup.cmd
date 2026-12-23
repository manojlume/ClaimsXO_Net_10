@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5_SetEnv.cmd


set /p sourceBackupFileName="Enter db backup filename: "
set sourceBackupFileNameWithPath=!CXC_DB_BACKUP_FOLDER!\!sourceBackupFileName! 
set targetDbName=!CXCDB!

rem Make sure the folder !CXC_DB_DATA_FOLDER!\!CXCDB!\ exists
set mdfFileNameWithPathOfTargetDb=!CXC_DB_DATA_FOLDER!\!CXCDB!\!CXCDB!.mdf
set ldfFileNameWithPathOfTargetDb=!CXC_DB_DATA_FOLDER!\!CXCDB!\!CXCDB!_log.ldf

rem In production, the logical names of mdf and ldf files of the source database is inconsistent with the source database name, hence the next 2 lines of code. Otherwise set them to CXCDB
set logicalNameOfSourceDbData=!CXCDBFORPORTAL!
set logicalNameOfSourceDbLog=!CXCDBFORPORTAL!_log


if not exist !sourceBackupFileNameWithPath! goto NOBACKUP


echo Restoring database from backup to %CXCDB%...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "ALTER DATABASE !targetDbName! SET OFFLINE WITH ROLLBACK IMMEDIATE"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "RESTORE DATABASE !targetDbName! FROM DISK = '!sourceBackupFileNameWithPath!' WITH MOVE '!logicalNameOfSourceDbData!' TO '!mdfFileNameWithPathOfTargetDb!', MOVE '!logicalNameOfSourceDbLog!' TO '!ldfFileNameWithPathOfTargetDb!', NORECOVERY, REPLACE"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "RESTORE DATABASE !targetDbName! WITH RECOVERY"
if errorlevel 1 goto DBRESTOREFAILED
echo  Restored %CXCDB% DB from backup
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Restored Database" -m "Restored %CXCDB% DB from backup" !CXC_SMTP_CONN_STRING!


goto TPAEND


:NOBACKUP
echo No Backup to Restore From
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - No Backup to Restore From" -m "No Backup to restore from" !CXC_SMTP_CONN_STRING!
goto TPAEND


:DBRESTOREFAILED
echo  Error restoring %CXCDB% DB from backup
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to restore Database" -m "Error restoring %CXCDBFORPORTAL% DB from %CXCDB%" !CXC_SMTP_CONN_STRING!
goto TPAEND


:TPAEND
 