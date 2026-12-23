@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call DataExtract_SetEnv.cmd


set /p sourceBackupFileName="Enter db backup filename: "
set sourceBackupFileNameWithPath=!CXC_DB_BACKUP_FOLDER!\!sourceBackupFileName! 
set targetDbName=!CXCDBFORPORTAL!
set tableName_operationState_cxcDb=OperationState
set tableName_operationState_cxcDbForPortal=OperationStateData


rem Make sure the folder !CXC_DB_DATA_FOLDER!\!CXCDBFORPORTAL!\ exists
set mdfFileNameWithPathOfTargetDb=!CXC_DB_DATA_FOLDER!\!CXCDBFORPORTAL!\!CXCDBFORPORTAL!.mdf
set ldfFileNameWithPathOfTargetDb=!CXC_DB_DATA_FOLDER!\!CXCDBFORPORTAL!\!CXCDBFORPORTAL!_log.ldf

rem In production, the logical names of mdf and ldf files of the source database is inconsistent with the source database name, hence the next 2 lines of code. Otherwise set them to CXCDB
set logicalNameOfSourceDbData=!CXCDBFORPORTAL!
set logicalNameOfSourceDbLog=!CXCDBFORPORTAL!_log


if not exist !sourceBackupFileNameWithPath! goto NOBACKUP

echo Copying User Info from %CXCDBFORPORTAL% to %CXCDB% before restore...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v FROMDB=%CXCDBFORPORTAL% TODB=%CXCDB% -i DataExtract_Copy_UserInfo.sql > nul

echo Copying Operation State Info from %CXCDBFORPORTAL% to %CXCDB% before restore...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v FROMDB=%CXCDBFORPORTAL% TODB=%CXCDB% FROMDB_TABLENAME=%tableName_operationState_cxcDbForPortal% TODB_TABLENAME=%tableName_operationState_cxcDb% -i DataExtract_Copy_OperationState.sql > nul


echo Restoring database from backup to %CXCDBFORPORTAL%...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "ALTER DATABASE !targetDbName! SET OFFLINE WITH ROLLBACK IMMEDIATE"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "RESTORE DATABASE !targetDbName! FROM DISK = '!sourceBackupFileNameWithPath!' WITH MOVE '!logicalNameOfSourceDbData!' TO '!mdfFileNameWithPathOfTargetDb!', MOVE '!logicalNameOfSourceDbLog!' TO '!ldfFileNameWithPathOfTargetDb!', NORECOVERY, REPLACE"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "RESTORE DATABASE !targetDbName! WITH RECOVERY"
if errorlevel 1 goto DBRESTOREFAILED


echo Copying User Info from %CXCDB% to %CXCDBFORPORTAL% after restore...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v FROMDB=%CXCDB% TODB=%CXCDBFORPORTAL% -i DataExtract_Copy_UserInfo.sql > nul

echo Copying Operation State Info from %CXCDB% to %CXCDBFORPORTAL% after restore...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v FROMDB=%CXCDB% TODB=%CXCDBFORPORTAL% FROMDB_TABLENAME=%tableName_operationState_cxcDb% TODB_TABLENAME=%tableName_operationState_cxcDbForPortal% -i DataExtract_Copy_OperationState.sql > nul

echo  Restored %CXCDBFORPORTAL% DB from backup
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Restored Database" -m "Restored %CXCDBFORPORTAL% DB from backup" !CXC_SMTP_CONN_STRING!

goto DATAEXTRACTEND


:NOBACKUP
echo No Backup to Restore From
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - No Backup to Restore From" -m "No Backup to restore from" !CXC_SMTP_CONN_STRING!
goto DATAEXTRACTEND


:DBRESTOREFAILED
echo  Error restoring %CXCDBFORPORTAL% DB from backup
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to restore Database" -m "Error restoring %CXCDBFORPORTAL% DB from %CXCDBFORPORTAL%" !CXC_SMTP_CONN_STRING!
goto DATAEXTRACTEND


:DATAEXTRACTEND
 