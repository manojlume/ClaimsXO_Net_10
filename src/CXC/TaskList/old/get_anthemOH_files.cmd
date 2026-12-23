@echo on
SETLOCAL ENABLEDELAYEDEXPANSION

rem Check if the ftp connection is working.
winscp.com /script=check_anthemOH_winscp.txt /log=log\anthemOH_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto errorsec


winscp.com /script=anthemOH_winscp.txt /log=log\anthemOH_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\anthemOH
IF NOT EXIST *.txt GOTO endsec
for %%i in (*.txt) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com claimconnex@tasconline.com -u "AnthemOH File downloaded" -m "AnthemOH file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
rem move /Y %%i hold
)
goto endsec


:errorsec
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into AnthemOH" -m "Problem logging into AnthemOH" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes


:endsec
cd \bin\winscp
