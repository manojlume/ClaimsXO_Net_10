@echo off

for /F "tokens=*" %%i in (PayFlex_Carrier_Ftp_Folders.txt) do (  

	cd H:\ftp\PayFlex\toCXC\claims\%%i\encrypted
	if errorlevel 1 goto DIRECTORYNOTFOUND

	del *.gz
	del *.psv
	
 
	gpg --batch --decrypt-files  --passphrase dummy  *.pgp  
	if errorlevel 1 goto ERRORUNDECRYPTING
	
	H:\bin\7zip\7z.exe x *.gz
	if errorlevel 1 goto ERRORUNZIPPING
	
	del *.gz
	move /Y *.txt H:\ftp\PayFlex\toCXC\claims\%%i\
	move /Y *.pgp H:\ftp\cxc\archive\PayFlex\encrypted\in\claims\%%i
 )

 
:DIRECTORYNOTFOUND
echo Directory not found
\bin\sendEmail.exe -f alertsqa@cxcnetwork.com  -t alertsqa@cxcnetwork.com -u "Test: Error Decrypting and Unzipping Claim Files" -m "Directory not found" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PayFlexEnd


:ERRORUNDECRYPTING
echo Error Decrypting and Unzipping Claim Files
\bin\sendEmail.exe -f alertsqa@cxcnetwork.com  -t alertsqa@cxcnetwork.com -u "Test: Error Decrypting Claim Files" -m "Error Decrypting Claim Files" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PayFlexEnd


:ERRORUNZIPPING
echo Error Decrypting and Unzipping Claim Files
\bin\sendEmail.exe -f alertsqa@cxcnetwork.com  -t alertsqa@cxcnetwork.com -u "Test: Error Unzipping Claim Files" -m "Error Unzipping Claim Files" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto PayFlexEnd



:PAYFLEXEND
cd H:\cxc



