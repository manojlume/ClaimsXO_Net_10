@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call HQYV5FTP_SetEnv.cmd

set /a "errorCode=0"

%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%:Beginning Encrypt Files" -m "Beginning Encrypt Files" !CXC_SMTP_CONN_STRING!

call HQYV5FTP_Encrypt_SubstantiatedTransactions.cmd

call HQYV5FTP_Encrypt_ManualFiles.cmd
