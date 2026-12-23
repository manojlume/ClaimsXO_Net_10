@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5_SetEnv.cmd

set /a "errorCode=0" 

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Archive DB backup zip" -m "Beginning Archive DB backup zip" !CXC_SMTP_CONN_STRING!

set operationName="Archive Database backup zips"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul

for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

set srcRarFileName=%CXCDB%_!mydate!.rar
set srcRarFileNameWithPath=!CXC_DB_BACKUP_ZIP_FOLDER!\!srcRarFileName! 

set tgtRarFileName=%CXCDB%_!mydate!.rar
if "%CXC_PURGE_DATA%"=="true" (
	set tgtRarFileName=%CXCDB%_Purge_!mydate!.rar
)

rem set rarFileNameWithPathWithSingleSlash=%rarFileNameWithPath:\\=\%
set tempFileNameWithPath=!CXC_TEMP_FOLDER!\checkS3Files.txt
rem set tempFileNameWithPathWithSingleSlash=%tempFileNameWithPath:\\=\%


echo archiving !srcRarFileNameWithPath! to  !tgtRarFileName! in s3...
rem this will only work if AWS CLI is already configured 
aws s3 cp !srcRarFileNameWithPath!  !CXC_AWS_S3_FOLDER_WITH_PATH!/!tgtRarFileName! > nul
if errorlevel 1 goto ARCHIVEFAILED
echo archived !srcRarFileNameWithPath!   


del /f !tempFileNameWithPath!
rem this will only work if AWS CLI is already configured 
aws s3 ls !CXC_AWS_S3_FOLDER_WITH_PATH!/  | find /I "!tgtRarFileName!" > !tempFileNameWithPath!


findstr "!tgtRarFileName!" !tempFileNameWithPath!
if errorlevel 1 goto ZIPNOTARCHIVED

del /f "!srcRarFileNameWithPath!"
echo deleted !srcRarFileNameWithPath! 

echo DBBackup Zip Archived
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: DBBackup Zip Archived" -m "Archived DB backup zip file !srcRarFileNameWithPath!" !CXC_SMTP_CONN_STRING!


sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND




:ARCHIVEFAILED
set errorCode=%ERRORLEVEL%
echo DBBackup Zip Archive Failed
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to archive DBBackup Zip" -m "Unable to archive DB backup zip file" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:ZIPNOTARCHIVED
set errorCode=%ERRORLEVEL%
echo !rarFileNameWithPath!  not found in archive
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to archive DBBackup Zip File" -m "DBBackup Zip File Not Found in Archive" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND	
 
:TPAEND
 




