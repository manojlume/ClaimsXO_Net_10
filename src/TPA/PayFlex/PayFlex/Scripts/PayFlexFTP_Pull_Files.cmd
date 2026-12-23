@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexFTP_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Pull Files" -m "Beginning Pull Files" !CXC_SMTP_CONN_STRING!

set operationName="Pull Files from TPA"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_TPA_APP_FOLDER%\PayFlexFTP_Check_Connection.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\PayFlexBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto TPAFTPERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_TPA_APP_FOLDER%\PayFlexFTP_Pull_Files.txt /log=log\PayFlexBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 set errorCode=%ERRORLEVEL%


if not exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\encrypted\*.gz.pgp goto TPANOELIG
for %%i in (%CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\encrypted\*.gz.pgp) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: %TPA_ID% Eligibility File downloaded" -m %TPA_ID% Eligibility file %%i downloaded !CXC_SMTP_CONN_STRING! 

 
if not exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\PF_TRA_*.gz.pgp goto TPANOTRANSACTION
for %%i in (%CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\PF_TRA_*.gz.pgp) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: %TPA_ID% Transaction File downloaded" -m %TPA_ID% Transaction file %%i downloaded !CXC_SMTP_CONN_STRING! 
 
 
for %%i in (%CXC_TPA_CXCFTP_FOLDER%\toCXC\mapping\*.psv) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: %TPA_ID% Mapping File downloaded" -m %TPA_ID% Mapping file %%i downloaded !CXC_SMTP_CONN_STRING! 


if exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\PF_PFSUBstantiatedClaims_*.gz.pgp (
	for %%i in (%CXC_TPA_CXCFTP_FOLDER%\toCXC\transactions\encrypted\PF_PFSUBstantiatedClaims_*.gz.pgp) do %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: %TPA_ID% Subtantantiated Transaction File downloaded" -m %TPA_ID% Subtantantiated Transaction file %%i downloaded !CXC_SMTP_CONN_STRING! 
	echo Downloaded %TPA_ID% Substantiated Transaction Files	
)

 
set /a claimFeedsCounter=0
set fileNames="Following %TPA_ID% Claim feeds have been downloaded:\n"
for /F "tokens=*" %%i in (%CXC_TPA_APP_FOLDER%\PayFlexFTP_CXCFTP_Folders.txt) do (
	if exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\encrypted\*.pgp (
		for %%j in (%CXC_TPA_CXCFTP_FOLDER%\toCXC\claims\%%i\encrypted\*.pgp) do (
			set /a claimFeedsCounter=!claimFeedsCounter!+1
			echo %%~nj >> log\PayFlexBatchOutput_%date:~10,4%%date:~4,2%%date:~7,2%.log
		)
	)
)
echo !claimFeedsCounter! %TPA_ID% Claim Files downloaded"
if !claimFeedsCounter! GTR 0 (
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: !claimFeedsCounter! %TPA_ID% Claim Files downloaded" -m !claimFeedsCounter! %TPA_ID% Claim Files downloaded !CXC_SMTP_CONN_STRING! 
) else ( 
	%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Zero %TPA_ID% Claim Files downloaded" -m Zero %TPA_ID% Claim Files downloaded !CXC_SMTP_CONN_STRING! 
)

if %errorCode% NEQ 0 goto TPAFTPPULLERROR

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul



set operationName="List Files not pulled from FTP"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_TPA_APP_FOLDER%\PayFlexFTP_List_Files.txt | findstr .psv.pgp > ..\ftp\PayFlex\fromCXC\reports\PayFlexFTP_FilesNotPulled_%date:~10,4%%date:~4,2%%date:~7,2%.txt
if errorlevel 1 goto TPAERROR

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Generated Files not Pulled Report" -m "Generated Files not Pulled Report" !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul


goto TPAEND


:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPANOELIG
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - No Eligibility file available to pull from %TPA_ID%" -m "No Eligibility file available to pull from %TPA_ID%" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPANOTRANSACTION
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - No Transaction file available to pull from %TPA_ID%" -m "No Transaction file available to pull from %TPA_ID%" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAFTPERROR
set errorCode=%ERRORLEVEL%
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Problem logging into %TPA_ID% FTP" -m "Problem logging into %TPA_ID% FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:TPAFTPPULLERROR
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Pulling Files from %TPA_ID% FTP" -m "Problem pulling files from %TPA_ID% FTP server" !CXC_SMTP_CONN_STRING!
goto TPAERROR

:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_TPA_APP_FOLDER% 

