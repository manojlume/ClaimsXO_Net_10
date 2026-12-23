@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexFTP_SetEnv.cmd

set /a "errorCode=0"
set fileExists=false
 
set operationName="Zip And Encrypt Manual File"
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i PayFlex_Insert_OperationState.sql > nul
if errorlevel 1 goto SQLCMDERROR

del %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.gz
del %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.pgp
for %%i in (%CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.csv  %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.psv ) do (
set fileExists=true
     %CXC_7ZIP_EXE_WITH_PATH% a -tgzip %%i.gz %%i
	 echo Zipped Manual file %%i
	 if errorlevel 1 goto ERRORZIPPING
	 
	 %CXC_GPG_EXE_WITH_PATH% --trust-model always  --output %%i.gz.pgp --encrypt --recipient %CXC_GPG_CURRENT_RECIPIENT% %%i.gz
	 if errorlevel 1 goto ERRORENCRYPTING
 	 echo Encrypted Manual file %%i
	 del %%i.gz
	 
	 move /Y %%i %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\backup\
)

if %fileExists% equ true (
copy /Y %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.pgp %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\encrypted
move /Y %CXC_TPA_CXCFTP_FOLDER%\fromCXC\manual\*.pgp %CXC_TPA_CXCARCHIVE_FOLDER%\encrypted\out\manual
echo Encrypted and Archived Manual files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Encrypted Manual Files" -m "Encrypted Manual Files" !CXC_SMTP_CONN_STRING!
)

if %fileExists% equ false (
echo There are no manual files. 
goto ERRORMOVECOPY
)

sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i PayFlex_Insert_OperationState.sql > nul

goto TPAEND	 
	 



:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR
	 

:ERRORMOVECOPY
set errorCode=%ERRORLEVEL%
echo Error Moving and Copying Manual Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to move and copy Manual Files" -m "Unable to move and copy Manual Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR 
 

:ERRORZIPPING
set errorCode=%ERRORLEVEL%
echo Error Zipping Manual Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to zip Manual Files" -m "Error zipping Manual Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR

 
:ERRORENCRYPTING
set errorCode=%ERRORLEVEL%
echo Error Zipping Manual Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to encrypt Manual Files" -m "Error Encrypting Manual Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd -S %CXCHOST% -U %CXCDBFORLOGGINGSTATUS_UID% -P %CXCDBFORLOGGINGSTATUS_PASSWORD% -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=%TPA_ID% OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -i PayFlex_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
echo appdir: %CXC_TPA_APP_FOLDER% 
cd %CXC_TPA_APP_FOLDER% 
echo appdir2: %CXC_TPA_APP_FOLDER% 


