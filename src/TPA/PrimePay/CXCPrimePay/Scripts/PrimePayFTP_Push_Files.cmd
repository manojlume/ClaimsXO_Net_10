@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"

set operationName="Push Files to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\PrimePayFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=%CXC_APP_FOLDER%\log\PrimePayBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto PRIMEPAYFTPERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\PrimePayFTP_Push_Files.txt /log=%CXC_APP_FOLDER%\log\PrimePayBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto PRIMEPAYFTPERROR
cd %CXC_APP_FOLDER%


if exist %CXC_PRIMEPAY_CXCFTP_FOLDER%\fromCXC\alegeus\*.mbi (
	for %%i in (%CXC_PRIMEPAY_CXCFTP_FOLDER%\fromCXC\alegeus\*.mbi) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: PrimePay - File uploaded" -m PrimePay file %%i uploaded !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_PRIMEPAY_CXCFTP_FOLDER%\fromCXC\alegeus\*.mbi
) else (
	do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIXE%: PrimePay Warning - No Alegeus Import files available to push to PrimePay" -m "No Alegeus Import files available to push to PrimePay" !CXC_SMTP_CONN_STRING! 
)


for %%i in (%CXC_PRIMEPAY_CXCFTP_FOLDER%\fromCXC\manual\*.csv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: PrimePay - File uploaded" -m PrimePay file %%i uploaded !CXC_SMTP_CONN_STRING! 
del /Q /F %CXC_PRIMEPAY_CXCFTP_FOLDER%\fromCXC\manual\*.csv

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


goto PRIMEPAYEND

:PRIMEPAYFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u  "%CXC_EMAIL_SUBJECT_PREFIX%: PrimePay Error - Problem logging into PrimePay" -m "Problem logging into PrimePay" !CXC_SMTP_CONN_STRING! 
goto PRIMEPAYERROR


:PRIMEPAYERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=PrimePay OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto PRIMEPAYEND


:PRIMEPAYEND
cd %CXC_APP_FOLDER%
