@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call ClarityFTP_SetEnv.cmd

set /a "errorCode=0"
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Push Files" -m "Beginning Push Files" !CXC_SMTP_CONN_STRING!

set operationName="Push Files to TPA"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i Clarity_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_TPA_APP_FOLDER%\ClarityFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\ClarityBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR


%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_TPA_APP_FOLDER%\ClarityFTP_Push_Files.txt /log=log\ClarityBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR
cd %CXC_TPA_APP_FOLDER%


if not exist %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.csv goto TPANOSUBSTANTIATEDTRANSACTION
for %%i in (%CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.csv) do \bin\sendEmail.exe -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: %TPA_ID% Subtantiated Transactions File" uploaded -m %TPA_ID% Subtantiated Transactions file %%i uploaded !CXC_SMTP_CONN_STRING! 
del /Q /F %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.csv

 
for %%i in (%CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.csv) do \bin\sendEmail.exe -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: %TPA_ID% Manual File uploaded" -m %TPA_ID% Manual file %%i uploaded !CXC_SMTP_CONN_STRING! 
del /Q /F %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.csv

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i Clarity_Insert_OperationState.sql > nul

goto TPAEND


:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPANOSUBSTANTIATEDTRANSACTION
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - No CXC Subtantiated Transaction file available to push to %TPA_ID%" -m "No CXC Transaction file available to push to %TPA_ID%" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Problem logging into %TPA_ID%" -m "Problem logging into %TPA_ID% FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i Clarity_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_TPA_APP_FOLDER%