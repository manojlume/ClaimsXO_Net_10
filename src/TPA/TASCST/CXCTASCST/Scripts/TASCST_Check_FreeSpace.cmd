@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call TASCST_SetEnv.cmd

set /a "errorCode=0"

set operationName="Check Free Space"

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i TASCST_Insert_OperationState.sql > nul

set uniFreeSpaceTempFileNameWithPath=!CXC_TEMP_FOLDER!\uni_FreeSpace.txt
set ansiFreeSpaceTempFileNameWithPath=!CXC_TEMP_FOLDER!\ansi_FreeSpace.txt



del /f !uniFreeSpaceTempFileNameWithPath!
del /f !ansiFreeSpaceTempFileNameWithPath!

 
wmic /output:!uniFreeSpaceTempFileNameWithPath!   /node:"%COMPUTERNAME%" LogicalDisk Where ^( DriveType="3" ^) Get DeviceID ^, FreeSpace  
type !uniFreeSpaceTempFileNameWithPath! | find /I !CXC_DB_DRIVE!> !ansiFreeSpaceTempFileNameWithPath!
 
@for /F  "tokens=2" %%i in (!ansiFreeSpaceTempFileNameWithPath!)   do   (
    set availableSpace=%%i
	echo Required Space in !CXC_DB_DRIVE! Drive for DB: !CXC_REQUIRED_FREE_DISKSPACE_FOR_DB! GB
	if !availableSpace! GTR 0 set availableSpace=!availableSpace:~0,-9!
	echo Available Space in !CXC_DB_DRIVE! Drive for DB: !availableSpace! GB approx
	
	if  !availableSpace! lss !CXC_REQUIRED_FREE_DISKSPACE_FOR_DB! goto NODISKSPACEFORDB
	echo Has enough free space in %CXC_DB_DRIVE%
	
)




del /f !uniFreeSpaceTempFileNameWithPath!
del /f !ansiFreeSpaceTempFileNameWithPath!

 
wmic /output:!uniFreeSpaceTempFileNameWithPath!   /node:"%COMPUTERNAME%" LogicalDisk Where ^( DriveType="3" ^) Get DeviceID ^, FreeSpace  
type !uniFreeSpaceTempFileNameWithPath! | find /I !CXC_DB_BACKUP_DRIVE!> !ansiFreeSpaceTempFileNameWithPath!
 
@for /F  "tokens=2" %%i in (!ansiFreeSpaceTempFileNameWithPath!)   do   (
    set availableSpace=%%i
	echo Required Space in !CXC_DB_BACKUP_DRIVE! Drive for DB Backup: !CXC_REQUIRED_FREE_DISKSPACE_FOR_DB_BACKUP! GB
	if !availableSpace! GTR 0 set availableSpace=!availableSpace:~0,-9!
	echo Available Space in !CXC_DB_BACKUP_DRIVE! Drive for DB Backup: !availableSpace! GB approx
	
	if  !availableSpace! lss !CXC_REQUIRED_FREE_DISKSPACE_FOR_DB_BACKUP! goto NODISKSPACEFORBACKUP
	echo Has enough free space in %CXC_DB_BACKUP_DRIVE%
)



sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i TASCST_Insert_OperationState.sql > nul

goto TPAEND


:NODISKSPACEFORDB
set errorCode=%ERRORLEVEL%
echo Not enough free space in %CXC_DB_DRIVE%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Not enough diskspace " -m "Not enough space in !CXC_DB_DRIVE!  in %COMPUTERNAME% for Database" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:NODISKSPACEFORBACKUP
set errorCode=%ERRORLEVEL%
echo Not enough free space in %CXC_DB_BACKUP_DRIVE%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Not enough diskspace" -m "Not enough space in !CXC_DB_BACKUP_DRIVE! in %COMPUTERNAME% to backup DB" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i TASCST_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
 

 


