@echo off
rem Check if the ftp connection is working.
winscp.com /script=check_mmoh_winscp.txt /log=log\MMOH_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto MMOHerror
winscp.com /script=mmoh_winscp.txt /log=log\MMOH_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\MMOH
for %%i in (*.txt) do (
 \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com  claimconnex@tasconline.com -u "MMOH File downloaded" -m "MMOH file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
 )
cd \bin\winscp
goto MMOHend
:MMOHerror
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into MMOH" -m "Problem logging into MMOH" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:MMOHend