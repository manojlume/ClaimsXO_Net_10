@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexFTP_SetEnv.cmd

set /a "errorCode=0"

set operationName="Zip And Encrypt CXC Substantiation File"

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

del %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.gz
del %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.pgp
for %%i in (%CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.psv) do (
     %CXC_7ZIP_EXE_WITH_PATH% a -tgzip %%i.gz %%i
	 echo Zipped CXC Substantiation file %%i
	 if errorlevel 1 goto ERRORZIPPING
	  
	 %CXC_GPG_EXE_WITH_PATH% --trust-model always  --output %%i.gz.pgp --encrypt --recipient %CXC_GPG_CURRENT_RECIPIENT% %%i.gz
	 if errorlevel 1 goto ERRORENCRYPTING
	 echo Encrypted CXC Substantiation file %%i
	 del %%i.gz
	 
	 move /Y %%i %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\backup\
)
copy /Y %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.pgp %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\encrypted
move /Y %CXC_TPA_CXCFTP_FOLDER%\fromCXC\transactions\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\out\transactions
echo Encrypted and Archived CXC Substantiation files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Encrypted CXC Substantiation Files" -m "Encrypted CXC Substantiation Files" !CXC_SMTP_CONN_STRING!

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul

goto TPAEND	 



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:ERRORZIPPING
set errorCode=%ERRORLEVEL%
echo Error Zipping CXC Substantiation Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to zip CXC Substantiation Files" -m "Error zipping CXC Substantiation Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR

 
:ERRORENCRYPTING
set errorCode=%ERRORLEVEL%
echo Error Encrypting CXC Substantiation Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to encrypt CXC Substantiation Files" -m "Error Encrypting CXC Substantiation Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND 

:TPAEND
cd %CXC_TPA_APP_FOLDER% 

