@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Beginning Encrypt Files" -m "Beginning Encrypt Files" !CXC_SMTP_CONN_STRING!

set /a "errorCode=0"
set fileExists=false
 
set operationName="Encrypt WEX Import File"
sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_STARTED% -i CXC_Insert_OperationState.sql > nul
 
if errorlevel 1 goto SQLCMDERROR


del %CXC_HSAB_CXCFTP_FOLDER%\fromCXC\wex\*.pgp
for %%i in (%CXC_HSAB_CXCFTP_FOLDER%\fromCXC\wex\*.xml ) do (
	 set fileExists=true
	 %CXC_GPG_EXE_WITH_PATH% --trust-model always  --output %%i.pgp --encrypt --recipient %CXC_HSAB_GPG_CURRENT_RECIPIENT% %%i
	 if errorlevel 1 goto ERRORENCRYPTING
 	 echo Encrypted WEX Import file %%i.pgp
	 del %%i	 
)


del %CXC_HSAB_CXCFTP_FOLDER%\fromCXC\xofilter\*.pgp
for %%i in (%CXC_HSAB_CXCFTP_FOLDER%\fromCXC\xofilter\*.txt ) do (
	 set fileExists=true
	 %CXC_GPG_EXE_WITH_PATH% --trust-model always  --output %%i.pgp --encrypt --recipient %CXC_HSAB_GPG_CURRENT_RECIPIENT% %%i
	 if errorlevel 1 goto ERRORENCRYPTINGTRIGGERFILE
 	 echo Encrypted Trigger file %%i.pgp
	 del %%i	 
)


if %fileExists% equ true (
copy /Y %CXC_HSAB_CXCFTP_FOLDER%\fromCXC\wex\*.pgp %CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\wex
move /Y %CXC_HSAB_CXCFTP_FOLDER%\fromCXC\wex\*.pgp %CXC_HSAB_CXCARCHIVE_FOLDER%\encrypted\out\claims
echo Encrypted and Archived WEX Import files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Encrypted WEX Import Files" -m "Encrypted WEX Import Files" !CXC_SMTP_CONN_STRING!
)


if %fileExists% equ true (
copy /Y %CXC_HSAB_CXCFTP_FOLDER%\fromCXC\xofilter\*.pgp %CXC_HSAB_CXCFTP_FOLDER%\encrypted\fromCXC\xofilter
move /Y %CXC_HSAB_CXCFTP_FOLDER%\fromCXC\xofilter\*.pgp %CXC_HSAB_CXCARCHIVE_FOLDER%\encrypted\out\xofilter
echo Encrypted and Archived Trigger files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB - Encrypted Trigger Files" -m "Encrypted Trigger Files" !CXC_SMTP_CONN_STRING!
)


if %fileExists% equ false (
echo There are no WEX Import files. 
goto ERRORMOVECOPY
)

sqlcmd !CXC_SQL_CMD_CONN_STRING! -v TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%ERRORLEVEL% State=%CXC_CONST_OPERATION_STATE_COMPLETED% -i CXC_Insert_OperationState.sql > nul

goto TPAEND




:SQLCMDERROR
set errorCode=%ERRORLEVEL%
echo Error running SQLCmd
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Error running SQLCmd" -m "Error running SQLCmd" !CXC_SMTP_CONN_STRING!
goto TPAERROR
	 

:ERRORMOVECOPY
set errorCode=%ERRORLEVEL%
echo Error Moving and Copying WEX Import Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Unable to move and copy WEX Import Files" -m "Unable to move and copy WEX Import Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR 
 

  
:ERRORENCRYPTING
set errorCode=%ERRORLEVEL%
echo Error encrypting WEX Import Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Unable to encrypt WEX Import Files" -m "Error Encrypting WEX Import Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR



:ERRORENCRYPTINGTRIGGERFILE
set errorCode=%ERRORLEVEL%
echo Error encrypting WEX Import Files
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: HSAB Error - Unable to encrypt Trigger Files" -m "Error Encrypting Trigger Files" !CXC_SMTP_CONN_STRING!
goto TPAERROR


:TPAERROR
sqlcmd !CXC_SQL_CMD_CONN_STRING! TODB=%CXCDBFORLOGGINGSTATUS% TpaId=HSAB OperationName=%operationName% ExitCode=%errorCode% State=%CXC_CONST_OPERATION_STATE_FAILED% -iCXC_Insert_OperationState.sql > nul
goto TPAEND 


:TPAEND
cd %CXC_TPA_APP_FOLDER% 

