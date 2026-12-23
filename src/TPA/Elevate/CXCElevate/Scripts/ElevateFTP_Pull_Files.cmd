@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - Beginning Pull Files" -m "Beginning Pull Files" !CXC_SMTP_CONN_STRING!

set operationName="Pull Files from TPA"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\ELEVATEFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\ELEVATEBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\ELEVATEFTP_Pull_Files.txt /log=log\ELEVATEBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 set errorCode=%ERRORLEVEL%


if not exist %CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\xofilter\Elevate_GroupMapping_*.csv goto TPANOGROUPMAP
for %%i in (%CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\xofilter\Elevate_GroupMapping_*.csv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - GroupMap File downloaded" -m ELEVATE GroupMap file %%i downloaded !CXC_SMTP_CONN_STRING! 


if not exist %CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\xofilter\Elevate_Control_*.csv goto TPANOCONTROL
for %%i in (%CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\xofilter\Elevate_Control_*.csv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - Control File downloaded" -m ELEVATE Control file %%i downloaded !CXC_SMTP_CONN_STRING! 


if not exist %CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\xofilter\Elevate_Eligibility_*.csv goto TPANOELIG
for %%i in (%CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\xofilter\Elevate_Eligibility_*.csv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - Eligibility File downloaded" -m ELEVATE Eligibility file %%i downloaded !CXC_SMTP_CONN_STRING! 

 
set /a claimFeedsCounter=0
set fileNames="Following ELEVATE Claim feeds have been downloaded:\n"
for /F "tokens=*" %%i in (%CXC_APP_FOLDER%\ELEVATEFTP_CXCFTP_Folders.txt) do (
	if exist %CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\claims\%%i\*.pgp (
		for %%j in (%CXC_ELEVATE_CXCFTP_FOLDER%\toCXC\claims\%%i\*.pgp) do (
			set /a claimFeedsCounter=!claimFeedsCounter!+1
			echo %%~nj >> log\ELEVATEBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
		)
	)
)
echo !claimFeedsCounter! ELEVATE Claim Files downloaded"
if !claimFeedsCounter! GTR 0 (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - !claimFeedsCounter! ELEVATE Claim Files downloaded" -m !claimFeedsCounter! ELEVATE Claim Files downloaded !CXC_SMTP_CONN_STRING! 
) else ( 
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: Error - Zero ELEVATE Claim Files downloaded" -m Zero ELEVATE Claim Files downloaded !CXC_SMTP_CONN_STRING! 
)

if %errorCode% NEQ 0 goto TPAFTPPULLERROR

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


rem echo Checking for files not pulled from FTP...
rem set operationName="List Files not pulled from FTP"
rem sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
rem %CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\ELEVATEFTP_List_Files.txt | findstr .pgp > %CXC_ELEVATE_CXCFTP_FOLDER%\fromCXC\reports\ELEVATEFTP_FilesNotPulled_%date:~10,4%%date:~4,2%%date:~7,2%.txt
rem if errorlevel 1 goto TPAERROR
rem %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE - Generated Files not Pulled Report" -m "Generated Files not Pulled Report" !CXC_SMTP_CONN_STRING!

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul


goto TPAEND


:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPANOGROUPMAP
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - No GroupMap file available to pull from ELEVATE" -m "No GroupMap file available to pull from ELEVATE" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPANOCONTROL
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - No Control file available to pull from ELEVATE" -m "No Control file available to pull from ELEVATE" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPANOELIG
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - No Eligibility file available to pull from ELEVATE" -m "No Eligibility file available to pull from ELEVATE" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: ELEVATE Error - Problem logging into ELEVATE FTP" -m "Problem logging into ELEVATE FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAFTPPULLERROR
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: Error - Pulling Files from ELEVATE FTP" -m "Problem pulling files from ELEVATE FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=ELEVATE OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i CXC_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_APP_FOLDER% 

