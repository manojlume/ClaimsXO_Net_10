@echo off
cd \bin\winscp

winscp.com /script=check_PayFlex_winscp.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\PayFlex_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto PAYFLEXFTPERROR

winscp.com /script=put_PayFlex_files.txt /log=log\PayFlex_%date:~10,4%%date:~4,2%%date:~7,2%.log

cd \ftp\PayFlex\fromCXC\transactions\encrypted
IF NOT EXIST *.gz.pgp GOTO PAYFLEXNOSUBSTANTIATEDTRANSACTION
for %%i in (*.gz.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Subtantiated Transactions File" uploaded -m PayFlex Subtantiated Transactions file %%i uploaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
del /Q /F *.gz.pgp


cd \ftp\PayFlex\fromCXC\manual\encrypted
for %%i in (*.gz.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Manual File uploaded" -m PayFlex Manual file %%i uploaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
del /Q /F *.gz.pgp
goto PAYFLEXEND

 
 
:PAYFLEXNOSUBSTANTIATEDTRANSACTION
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "ST: No CXC Subtantiated Transaction file available to push to PayFlex" -m "No CXC Transaction file available to push to PayFlex" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PAYFLEXEND
 

:PAYFLEXFTPERROR
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "ST: Problem logging into PayFlex" -m "Problem logging into PayFlex FTP server" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PAYFLEXEND




:PAYFLEXEND
cd \bin\winscp
