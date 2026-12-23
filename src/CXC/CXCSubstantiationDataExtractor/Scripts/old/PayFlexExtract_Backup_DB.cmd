@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexExtract_SetEnv.cmd

set /a "errorCode=0"

set operationName="Backup Portal Database after workflow"
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlexExtract_Insert_OperationState.sql > nul


echo !CXC_DB_BACKUP_FOLDER!
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

set backupFileName=%CXCDBFORPORTAL%_%mydate%.bak
set backupFileNameWithPath=!CXC_DB_BACKUP_FOLDER!\!backupFileName! 

set bakFileNames=*.bak
set bakFileNamesWithPath=!CXC_DB_BACKUP_FOLDER!\!bakFileNames!  

set bak2FileNames=*.bak2

set beforeMatchBackupFileNames=%CXCDBFORPORTAL%_BeforeMatch*.bak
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
sqlcmd -E -b -S %CXCHOST%  -Q "BACKUP DATABASE %CXCDBFORPORTAL% TO DISK = '!backupFileNameWithPath!'"
if errorlevel 1 goto DBBACKUPFAILED


echo Backed up PayFlex DB %CXCDBFORPORTAL% after workflow
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Backed up Portal DB after workflow" -m "Backed up Portal DB %CXCDBFORPORTAL% after workflow" !CXC_SMTP_CONN_STRING!

sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlexExtract_Insert_OperationState.sql > nul

goto PAYFLEXEND





:DBBACKUPFAILED
set errorCode=%ERRORLEVEL%
echo Error backing up %CXCDBFORPORTAL% database
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Database Backup Failed" -m "Unable to backup database xos_wip" !CXC_SMTP_CONN_STRING!
goto PAYFLEXERROR

:PAYFLEXERROR
sqlcmd -E -S %CXCHOST% -v TODB=%CXCDBFORPORTALFORLOGGINGSTATUS% TpaId=PayFlex OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Extract_Insert_OperationState.sql > nul
goto PAYFLEXEND	

:PAYFLEXEND
