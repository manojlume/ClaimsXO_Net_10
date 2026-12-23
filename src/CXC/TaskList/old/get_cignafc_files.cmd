@echo off
rem Check if the ftp connection is working.
winscp.com /script=check_cignafc_winscp.txt /log=log\CignaFC_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto Cignaerror
winscp.com /script=cignafc_winscp.txt /log=log\CignaFC_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\flexcorp\cigna
for %%i in (*.txt) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com  claimconnex@tasconline.com -u "Cigna FC File downloaded" -m "Cigna FC file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
rem move /Y %%i hold
)
cd \bin\winscp
goto Cignaend
:Cignaerror
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into Cigna" -m "Problem logging into Cigna" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:Cignaend