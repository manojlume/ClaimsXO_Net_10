@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5FTP_SetEnv.cmd

set /a "errorCode=0"

set operationName="Decrypt And Unzip Eligibility File"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQYV5_Insert_OperationState.sql > nul


if not exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\encrypted\*.pgp goto NOELIGIBILITY
%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\encrypted\*.pgp
if errorlevel 1 goto ERRORDECRYPTING
echo Decrypted Eligibility Filter


%CXC_7ZIP_EXE_WITH_PATH% x -o%CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\ %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\encrypted\*.gz
if errorlevel 1 goto ERRORUNZIPPING
echo Unzipped Eligibility Filter
del %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\encrypted\*.gz
move /Y %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\encrypted\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\xofilter\
echo Archived Eligibility Filter


rem if not exist %CXC_TPA_CXCFTP_FOLDER%\toCXC\mapping\encrypted\*.pgp goto NOMAPPING
rem %CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\toCXC\mapping\encrypted\*.pgp
rem if errorlevel 1 goto ERRORDECRYPTING
rem echo Decrypted Group Map file
rem 
rem 
rem %CXC_7ZIP_EXE_WITH_PATH% x -o%CXC_TPA_CXCFTP_FOLDER%\toCXC\mapping\ %CXC_TPA_CXCFTP_FOLDER%\toCXC\mapping\encrypted\*.gz
rem if errorlevel 1 goto ERRORUNZIPPING
rem echo Unzipped Group Map file
rem del %CXC_TPA_CXCFTP_FOLDER%\toCXC\mapping\encrypted\*.gz
rem move /Y %CXC_TPA_CXCFTP_FOLDER%\toCXC\mapping\encrypted\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\mapping\
rem echo Archived Group Map file

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQYV5_Insert_OperationState.sql > nul

goto TPAEND



:NOELIGIBILITY
set errorCode=%ERRORLEVEL%
echo Eligibility File is missing
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Eligibility File is missing" -m "Eligibility File is missing" !CXC_SMTP_CONN_STRING!
goto TPAERROR

rem :NOMAPPING
rem set errorCode=%ERRORLEVEL%
rem echo Group Map File is missing
rem %CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Group Map File is missing" -m "Group Map File is missing" !CXC_SMTP_CONN_STRING!
rem goto TPAERROR

:ERRORDECRYPTING
set errorCode=%ERRORLEVEL%
echo Error Decrypting Eligibility Filter
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to decrypt Filter" -m "Error Decrypting Filter" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORUNZIPPING
set errorCode=%ERRORLEVEL%
echo Error Unzipping Eligibility Filter
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to unzip Filter" -m "Error Unzipping Filter" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQYV5_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_TPA_APP_FOLDER% 



