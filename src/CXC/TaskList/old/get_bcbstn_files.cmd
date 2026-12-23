@echo off
rem Check if the ftp connection is working.
winscp.com /script=check_bcbstn_winscp.txt /log=log\BCBSTN_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto BCBSTNerror

winscp.com /script=bcbstn_winscp.txt /log=log\BCBSTN_%date:~10,4%%date:~4,2%%date:~7,2%.log

cd \ftp\bcbst
for %%i in (*.txt) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com  claimconnex@tasconline.com -u "BCBSTN File downloaded" -m "BCBSTN file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
)

goto BCBSTNend

:BCBSTNerror
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into BCBSTN" -m "Problem logging into BCBSTN" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes

:BCBSTNend
cd \bin\winscp