@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

rem set srcReportFileName=HSABFTP_FilesNotPulled_!mydate!.txt
rem set srcReportFileNameWithPath=%CXC_HSAB_CXCFTP_FOLDER%\fromCXC\reports\!srcReportFileName! 
rem set tgtReportFileName=!srcReportFileName!

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Beginning Push Files" -m "Beginning Push Files" !CXC_SMTP_CONN_STRING!

set operationName="Push Files to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\HSABFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\HSABBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR


%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\HSABFTP_Push_Files.txt /log=log\HSABBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR
cd %CXC_APP_FOLDER%



if exist %CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\wex\*.xml.pgp ( 
	for %%i in (%CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\wex\*.xml.pgp) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - WEX Import File uploaded" -m "HSAB WEX Import File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\wex\*xml.pgp
) else (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Warning - No WEX Import files available to push to HSAB" -m "No WEX Import files available to push to HSAB" !CXC_SMTP_CONN_STRING! 
)


if exist %CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\xofilter\*.txt.pgp ( 
	for %%i in (%CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\xofilter\*.txt.pgp) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Trigger File uploaded" -m "Trigger File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\xofilter\*txt.pgp
) else (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Warning - No Trigger files available to push to HSAB" -m "No Trigger files available to push to HSAB" !CXC_SMTP_CONN_STRING! 
)

rem for %%i in (%CXC_HSAB_CXCFTP_FOLDER%\fromCXC\reports\HSABFTP_FilesNotPulled_*.txt) do (
rem 	\bin\sendEmail.exe -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - List of files not pulled uploaded" -m HSAB List of files not pulled %%i uploaded %CXC_SMTP_CONN_STRING%
rem 	aws s3 cp %%i  s3://%CXC_S3_BUCKET%/archive/HSAB/out/reports/%%~nxi
rem 	del /Q /F %%i
rem )

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:TPANOSUBSTANTIATEDTRANSACTION
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - No CXC Subtantiated Transaction file available to push to HSAB" -m "No CXC Transaction file available to push to HSAB" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Problem logging into HSAB" -m "Problem logging into HSAB FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_APP_FOLDER%