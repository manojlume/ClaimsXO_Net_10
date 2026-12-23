@echo off
rem Check if the ftp connection is working.
winscp.com /script=check_ghc_winscp.txt /log=log\GHC_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto GHCerror
winscp.com /script=ghc_winscp.txt /log=log\GHC_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\ghc
for %%i in (*.*) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com  claimconnex@tasconline.com -u "GHC File downloaded" -m "GHC file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
)
cd \bin\winscp
goto GHCend
:GHCerror
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into GHC" -m "Problem logging into GHC" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:GHCend