@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning AfterWokflow DB backup" -m "Beginning AfterWokflow DB backup" !CXC_SMTP_CONN_STRING!

set operationName="Backup Database after workflow"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul


echo !CXC_DB_BACKUP_FOLDER!
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

set backupFileName=%CXCDB%_%mydate%.bak
set backupFileNameWithPath=!CXC_DB_BACKUP_FOLDER!\!backupFileName! 

set bakFileNames=*.bak
set bakFileNamesWithPath=!CXC_DB_BACKUP_FOLDER!\!bakFileNames!  

set bak2FileNames=*.bak2

set beforeMatchBackupFileNames=%CXCDB%_BeforeMatch*.bak
set beforeMatchBackupFileNamesWithPath=!CXC_DB_BACKUP_FOLDER!\!beforeMatchBackupFileNames! 

set bak3FileNames=*.bak3
set bak3FileNamesWithPath=!CXC_DB_BACKUP_FOLDER!\!bak3FileNames!  

ren !beforeMatchBackupFileNamesWithPath! !bak3FileNames!
echo "Renamed beforeMatch .bak files in !CXC_DB_BACKUP_FOLDER! folder to beforeMatch .bak3 "

ren !bakFileNamesWithPath! !bak2FileNames!
echo "Renamed old backups in !CXC_DB_BACKUP_ZIP_FOLDER! folder to .bak2 "

ren !bak3FileNamesWithPath! !bakFileNames!
echo "Renamed beforeMatch bak3 files in !CXC_DB_BACKUP_ZIP_FOLDER! folder to beforeMatch .bak files "

echo Backing up database...
sqlcmd !CXC_SQL_CMD_CONN_STRING! -b  -Q "BACKUP DATABASE %CXCDB% TO DISK = '!backupFileNameWithPath!'"
if errorlevel 1 goto DBBACKUPFAILED


echo Backed up HQYV5 DB %CXCDB% after workflow
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Backed up HQYV5 DB after workflow" -m "Backed up HQYV5 DB %CXCDB% after workflow" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND





:DBBACKUPFAILED
set errorCode=%ERRORLEVEL%
echo Error backing up %CXCDB% database
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Database Backup Failed" -m "Unable to backup database xos_wip" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND	

:TPAEND
