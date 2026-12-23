@echo off

winscp.com /script=check_wex_winscp.txt /log=log\WEX_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto Error
winscp.com /script=wex_winscp.txt /log=log\WEX_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\banks\wex
for %%i in (*.csv) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "WEX File downloaded" -m "WEX file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes

)
cd \bin\winscp
goto End
:Error
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into WEX" -m "Problem logging into WEX" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:End