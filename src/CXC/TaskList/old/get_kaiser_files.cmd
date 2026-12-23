@echo off
rem Check if the ftp connection is working.
winscp.com /script=check_kaiser_winscp.txt /log=log\HH_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto HHerror
winscp.com /script=kaiser_winscp.txt /log=log\HH_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\flexcorp\HH
for %%i in (*.txt) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com claimconnex@tasconline.com -u "HH-Kaiser File downloaded" -m "HH-Kaiser file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
)
cd \bin\winscp
goto HHend
:HHerror
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into Kaiser" -m "Problem logging into Kaiser" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:HHend