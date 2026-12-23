

rem Map Network drive
net use %1: /delete
net use %1: %2 /user:%3 %4 /persistent:no
dir %1: /ad > nul

if %errorlevel% neq 0 (
        echo Error mapping network drive %1
		echo Error Code: %errorlevel%
		%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS% -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_EMAIL_SUBJECT_PREFIX%: Error mapping network drive" -m "Mapping network drive errored out with error code: %errorlevel%" !CXC_SMTP_CONN_STRING!
    ) else (
        echo Network drive %1: mapped successfully.
    )
