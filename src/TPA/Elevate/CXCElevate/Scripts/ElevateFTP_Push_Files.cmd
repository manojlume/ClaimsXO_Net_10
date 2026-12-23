@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

rem set srcReportFileName=ELEVATEFTP_FilesNotPulled_!mydate!.txt
rem set srcReportFileNameWithPath=%CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\reports\!srcReportFileName! 
rem set tgtReportFileName=!srcReportFileName!

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - Beginning Push Files" -m "Beginning Push Files" !CXC_SMTP_CONN_STRING!

set operationName="Push Files to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\ELEVATEFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\ELEVATEBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR


%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\ELEVATEFTP_Push_Files.txt /log=log\ELEVATEBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR
cd %CXC_APP_FOLDER%



if exist %CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\import\Elevate_*.csv ( 
	for %%i in (%CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\import\Elevate_*.csv) do \bin\sendEmail.exe -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - Import File uploaded" -m ELEVATE Import File %%i uploaded !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\import\Elevate_*.csv
) else (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Warning - No Import file available to push to ELEVATE" -m "No Import file available to push to ELEVATE" !CXC_SMTP_CONN_STRING! 
)


if exist %CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\manual\Elevate_Manual_*.csv ( 
	for %%i in (%CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\manual\Elevate_Manual_*.csv) do \bin\sendEmail.exe -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - Manual Claim File uploaded" -m Manual Claim file %%i uploaded !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\manual\Elevate_Manual_*.csv
) else (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Warning - No Manual Claim file available to push to ELEVATE" -m "No Manual Claim file available to push to ELEVATE" !CXC_SMTP_CONN_STRING! 
)




rem for %%i in (%CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\reports\ELEVATEFTP_FilesNotPulled_*.txt) do (
rem 	\bin\sendEmail.exe -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - List of files not pulled uploaded" -m ELEVATE List of files not pulled %%i uploaded %CXC_SMTP_CONN_STRING%
rem 	aws s3 cp %%i  s3://%CXC_S3_BUCKET%/archive/ELEVATE/out/reports/%%~nxi
rem 	del /Q /F %%i
rem )

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:TPANOSUBSTANTIATEDTRANSACTION
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - No CXC Subtantiated Transaction file available to push to ELEVATE" -m "No CXC Transaction file available to push to ELEVATE" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - Problem logging into ELEVATE" -m "Problem logging into ELEVATE FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_APP_FOLDER%