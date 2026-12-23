rem @echo off
cd \bin\winscp

winscp.com /script=check_PayFlex_winscp.txt /parameter %date:~10,4%%date:~4,2%%date:~7,2% /log=log\PayFlex_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto PAYFLEXFTPERROR

winscp.com /script=get_PayFlex_files.txt /log=log\PayFlex_%date:~10,4%%date:~4,2%%date:~7,2%.log
 
 
cd \ftp\PayFlex\toCXC\xofilter\encrypted
IF NOT EXIST *.gz.pgp GOTO PAYFLEXNOELIG
for %%i in (*.gz.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Eligibility File downloaded" -m PayFlex Eligibility file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 


cd \ftp\PayFlex\toCXC\transactions\encrypted
IF NOT EXIST PF_TRA_*.gz.pgp GOTO PAYFLEXNOTRANSACTION
for %%i in (PF_TRA_*.gz.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Transaction File downloaded" -m PayFlex Transaction file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 


cd \ftp\PayFlex\toCXC\transactions\encrypted
IF EXIST PF_PFSUBstantiatedClaims_*.gz.pgp (
	for %%i in (PF_PFSUBstantiatedClaims_*.gz.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Subtantantiated Transaction File downloaded" -m PayFlex Subtantantiated Transaction file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
)


cd \ftp\PayFlex\toCXC\claims\DeltaDental\encrypted
IF EXIST *.txt.pgp (
	for %%i in (*.txt.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Claim File downloaded" -m PayFlex Claim file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
)

cd \ftp\PayFlex\toCXC\claims\HCSC\encrypted
IF EXIST *.txt.pgp (
	for %%i in (*.txt.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Claim File downloaded" -m PayFlex Claim file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
)

cd \ftp\PayFlex\toCXC\claims\Aetna\encrypted
IF EXIST *.txt.pgp (
	for %%i in (*.txt.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Claim File downloaded" -m PayFlex Claim file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
)

cd \ftp\PayFlex\toCXC\claims\PayFlex\encrypted
IF EXIST *.txt.pgp (
	for %%i in (*.psv.pgp) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "ST: PayFlex Claim File downloaded" -m PayFlex Claim file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
)
goto PAYFLEXEND




:PAYFLEXNOELIG
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "ST: No Eligibility file available to pull from PayFlex" -m "No Eligibility file available to pull from PayFlex" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PAYFLEXEND


:PAYFLEXNOTRANSACTION
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "ST: No Transaction file available to pull from PayFlex" -m "No Transaction file available to pull from PayFlex" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PAYFLEXEND




:PAYFLEXFTPERROR
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "ST: Problem logging into PayFlex" -m "Problem logging into PayFlex FTP server" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PAYFLEXEND

:PAYFLEXEND
cd \bin\winscp

