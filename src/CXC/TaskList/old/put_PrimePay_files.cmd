rem @echo off
cd \bin\winscp

winscp.com /script=check_PrimePay_winscp.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\PrimePay_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto PrimePayerror

winscp.com /script=put_PrimePay_files.txt /log=log\PrimePay_%date:~10,4%%date:~4,2%%date:~7,2%.log

cd \ftp\PrimePay\fromCXC\alegeus
for %%i in (*.mbi) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u PrimePay File uploaded -m PrimePay file %%i uploaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
del /Q /F *.mbi

cd \ftp\PrimePay\fromCXC\manual
for %%i in (*.csv) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u PrimePay File uploaded -m PrimePay file %%i uploaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
del /Q /F *.csv

goto PrimePayend


:END
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "No files available to push to PrimePay" -m "No files available to push to PrimePay" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PrimePayend

:PrimePayerror
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "Problem logging into PrimePay" -m "Problem logging into PrimePay" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes

:PrimePayend
cd \bin\winscp
