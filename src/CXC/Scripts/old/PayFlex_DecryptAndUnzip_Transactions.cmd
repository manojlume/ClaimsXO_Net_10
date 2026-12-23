@echo off

cd H:\ftp\PayFlex\toCXC\transactions\encrypted
if errorlevel 1 goto PayFlex_Error
 

gpg --batch --decrypt-files  --passphrase dummy  *.pgp
if errorlevel 1 goto ERRORDECRYPTING

H:\bin\7zip\7z.exe x *.gz
if errorlevel 1 goto ERRORUNZIPPING
del *.gz

move /Y *.psv H:\ftp\PayFlex\toCXC\transactions\
move /Y *.pgp H:\ftp\cxc\archive\PayFlex\encrypted\in\transactions
 



:DIRECTORYNOTFOUND
echo Directory not found
\bin\sendEmail.exe -f alertsqa@cxcnetwork.com  -t alertsqa@cxcnetwork.com -u "Test: Error Decrypting and Unzipping Transactions file" -m "Directory not found" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PayFlexEnd


:ERRORDECRYPTING
echo Error Decrypting and Unzipping Claim Files
\bin\sendEmail.exe -f alertsqa@cxcnetwork.com  -t alertsqa@cxcnetwork.com -u "Test: Error Decrypting Transactions file" -m "Error Decrypting Transactions file" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PayFlexEnd


:ERRORUNZIPPING
echo Error Decrypting and Unzipping Claim Files
\bin\sendEmail.exe -f alertsqa@cxcnetwork.com  -t alertsqa@cxcnetwork.com -u "Test: Error Unzipping Transactions file" -m "Error Unzipping Transactions file" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PayFlexEnd



:PAYFLEXEND
cd H:\cxc


