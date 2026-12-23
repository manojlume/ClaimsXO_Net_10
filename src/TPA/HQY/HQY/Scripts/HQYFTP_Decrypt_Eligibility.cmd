@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYFTP_SetEnv.cmd

set /a "errorCode=0"

set operationName="Decrypt Eligibility Filter and Channel Only Filter"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i HQY_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

if not exist %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp goto NOELIGIBILITY

for /f "skip=1 eol=: delims=" %%F in ('dir /b /o-d %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*_Eligibility_*.pgp') do @del "%CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\%%F"
echo deleted all but latest eligibility

if exist %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*_EMPLOYER_CHANNEL_ONLY_MATCH_*.pgp (
	for /f "skip=1 eol=: delims=" %%F in ('dir /b /o-d %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*_EMPLOYER_CHANNEL_ONLY_MATCH_*.pgp') do @del "%CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\%%F"
	echo deleted all but latest Channel Only Filter
)

%CXC_GPG_EXE_WITH_PATH% --batch --decrypt-files  --passphrase %CXC_GPG_PASSWORD%  %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp
move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\in\xofilter\
move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*_Eligibility_*.txt %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\

if exist %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*_EMPLOYER_CHANNEL_ONLY_MATCH_*.psv (
	move /Y %CXC_TPA_CXCFTP_FOLDER%\encrypted\toCXC\xofilter\*_EMPLOYER_CHANNEL_ONLY_MATCH_*.psv %CXC_TPA_CXCFTP_FOLDER%\toCXC\xofilter\
)
if errorlevel 1 goto ERRORDECRYPTING
echo Decrypted Eligibility Filter and Channel Only Filter

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i HQY_Insert_OperationState.sql > nul

goto TPAEND


:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:NOELIGIBILITY
set errorCode=%ERRORLEVEL%
echo Eligibility File is missing
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Eligibility File is missing" -m "Eligibility File is missing" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORDECRYPTING
set errorCode=%ERRORLEVEL%
echo Error Decrypting Filters
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to decrypt Eligibility Filter" -m "Error Decrypting Eligibility Filter" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i HQY_Insert_OperationState.sql > nul
goto TPAEND


:TPAEND
cd %CXC_TPA_APP_FOLDER% 
