
cd H:\ftp\PayFlex\toCXC\claims\HCSC\encrypted

if errorlevel 1 goto PayFlex_Error

del *.gz
del *.psv
 

 
gpg --batch --decrypt-files  --passphrase dummy  *.pgp
H:\bin\7zip\7z.exe x *.gz
del *.gz
move /Y *.txt H:\ftp\PayFlex\toCXC\claims\HCSC\
move /Y *.pgp H:\ftp\cxc\archive\PayFlex\encrypted\in\claims\HCSC
 


:PayFlex_Error
cd H:\cxc



:PayFlex_End
cd H:\cxc



