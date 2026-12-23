@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - Beginning Push Files" -m "Beginning Push Files" !CXC_SMTP_CONN_STRING!

set operationName="Push Files to TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\GDIFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\GDIBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR


%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\GDIFTP_Push_Files.txt /log=log\GDIBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR
cd %CXC_APP_FOLDER%


set lh1Found=false
if exist %CXC_GDI_CXCFTP_FOLDER%\fromcxc\LH1\GDI_LH1_*.xml set lh1Found=true
if exist %CXC_GDI_CXCFTP_FOLDER%\fromcxc\LH1\GDI_REPROCESS_LH1_*.xml set lh1Found=true
if %lh1Found% equ true (
	for %%i in (%CXC_GDI_CXCFTP_FOLDER%\fromcxc\LH1\GDI_LH1_*.xml) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - LH1 File uploaded" -m "GDI LH1 File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	for %%i in (%CXC_GDI_CXCFTP_FOLDER%\fromcxc\LH1\GDI_REPROCESS_LH1_*.xml) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - LH1 Reprocess File uploaded" -m "GDI LH1 Reprocess File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_GDI_CXCFTP_FOLDER%\fromcxc\LH1\GDI_LH1_*.xml 2>nul
	del /Q /F %CXC_GDI_CXCFTP_FOLDER%\fromcxc\LH1\GDI_REPROCESS_LH1_*.xml 2>nul
) else (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI Warning - No LH1 files available to push to GDI" -m "No LH1 files available to push to GDI" !CXC_SMTP_CONN_STRING! 
)


set manualFound=false
if exist %CXC_GDI_CXCFTP_FOLDER%\fromcxc\manual\GDI_MANUAL_*.csv set manualFound=true
if exist %CXC_GDI_CXCFTP_FOLDER%\fromcxc\manual\GDI_REPROCESS_MANUAL_*.csv set manualFound=true
if %manualFound% equ true (
	for %%i in (%CXC_GDI_CXCFTP_FOLDER%\fromcxc\manual\GDI_MANUAL_*.csv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - Manual File uploaded" -m "GDI Manual File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	for %%i in (%CXC_GDI_CXCFTP_FOLDER%\fromcxc\manual\GDI_REPROCESS_MANUAL_*.csv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - Manual Reprocess File uploaded" -m "GDI Manual Reprocess File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_GDI_CXCFTP_FOLDER%\fromcxc\manual\GDI_MANUAL_*.csv 2>nul
	del /Q /F %CXC_GDI_CXCFTP_FOLDER%\fromcxc\manual\GDI_REPROCESS_MANUAL_*.csv 2>nul
) else (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI Warning - No Manual files available to push to GDI" -m "No Manual files available to push to GDI" !CXC_SMTP_CONN_STRING! 
)


if exist %CXC_GDI_CXCFTP_FOLDER%\fromcxc\reports\EmployeeNameMatch_*.csv ( 
	for %%i in (%CXC_GDI_CXCFTP_FOLDER%\fromcxc\reports\EmployeeNameMatch_*.csv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - Report File uploaded" -m "GDI Report File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_GDI_CXCFTP_FOLDER%\fromcxc\reports\EmployeeNameMatch_*.csv
)


set algFound=false
if exist %CXC_GDI_CXCFTP_FOLDER%\fromcxc\ALG\LumeLight.ClaimFeed.*.mbi set algFound=true
if exist %CXC_GDI_CXCFTP_FOLDER%\fromcxc\ALG\LumeLight.Reprocess.ClaimFeed.*.mbi set algFound=true
if %algFound% equ true (
	for %%i in (%CXC_GDI_CXCFTP_FOLDER%\fromcxc\ALG\LumeLight.ClaimFeed.*.mbi) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - ALG File uploaded" -m "GDI ALG File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	for %%i in (%CXC_GDI_CXCFTP_FOLDER%\fromcxc\ALG\LumeLight.Reprocess.ClaimFeed.*.mbi) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI - ALG Reprocess File uploaded" -m "GDI ALG Reprocess File %%i uploaded" !CXC_SMTP_CONN_STRING! 
	del /Q /F %CXC_GDI_CXCFTP_FOLDER%\fromcxc\ALG\LumeLight.ClaimFeed.*.mbi 2>nul
	del /Q /F %CXC_GDI_CXCFTP_FOLDER%\fromcxc\ALG\LumeLight.Reprocess.ClaimFeed.*.mbi 2>nul
) else (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI Warning - No ALG files available to push to GDI" -m "No ALG files available to push to GDI" !CXC_SMTP_CONN_STRING! 
)

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto TPAEND



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:TPAFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: GDI Error - Problem logging into GDI" -m "Problem logging into GDI FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=GDI OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_APP_FOLDER%
