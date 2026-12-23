@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Beginning Pull Files" -m "Beginning Pull Files" !CXC_SMTP_CONN_STRING!

set operationName="Pull Files from TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\HSABFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\HSABBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\HSABFTP_Pull_Files.txt /log=log\HSABBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 set errorCode=%ERRORLEVEL%


if not exist %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp goto TPANOELIG
for %%i in (%CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Eligibility File downloaded" -m "HSAB Eligibility file %%i downloaded" !CXC_SMTP_CONN_STRING! 

 
set /a claimFeedsCounter=0
set fileNames="Following HSAB Claim feeds have been downloaded:\n"
for /F "tokens=*" %%i in (%CXC_APP_FOLDER%\HSABFTP_CXCFTP_Folders.txt) do (
	if exist %CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.pgp (
		for %%j in (%CXC_HSAB_CXCFTP_FOLDER%\encrypted\toCXC\claims\%%i\*.pgp) do (
			set /a claimFeedsCounter=!claimFeedsCounter!+1
			echo %%~nj >> log\HSABBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
		)
	)
)
echo !claimFeedsCounter! HSAB Claim Files downloaded"
if !claimFeedsCounter! GTR 0 (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - !claimFeedsCounter! HSAB Claim Files downloaded" -m "!claimFeedsCounter! HSAB Claim Files downloaded" !CXC_SMTP_CONN_STRING! 
) else ( 
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: Error - Zero HSAB Claim Files downloaded" -m "Zero HSAB Claim Files downloaded" !CXC_SMTP_CONN_STRING! 
)

if %errorCode% NEQ 0 goto TPAFTPPULLERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


rem echo Checking for files not pulled from FTP...
rem set operationName="List Files not pulled from FTP"
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
rem %CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\HSABFTP_List_Files.txt | findstr .pgp > %CXC_HSAB_CXCFTP_FOLDER%\fromCXC\reports\HSABFTP_FilesNotPulled_%date:~10,4%%date:~4,2%%date:~7,2%.txt
rem if errorlevel 1 goto TPAERROR
rem %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Generated Files not Pulled Report" -m "Generated Files not Pulled Report" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


goto TPAEND


:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPANOELIG
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - No Eligibility file available to pull from HSAB" -m "No Eligibility file available to pull from HSAB" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Problem logging into HSAB FTP" -m "Problem logging into HSAB FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAFTPPULLERROR
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: Error - Pulling Files from HSAB FTP" -m "Problem pulling files from HSAB FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_APP_FOLDER% 

