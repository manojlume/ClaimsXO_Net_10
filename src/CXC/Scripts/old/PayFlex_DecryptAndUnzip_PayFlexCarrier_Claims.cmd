
cd H:\ftp\PayFlex\toCXC\claims\PayFlex\encrypted

if errorlevel 1 goto PayFlex_Error

del *.gz
del *.psv
 

 
gpg --batch --decrypt-files  --passphrase dummy  *.pgp
H:\bin\7zip\7z.exe x *.gz
del *.gz
move /Y *.psv H:\ftp\PayFlex\toCXC\claims\PayFlex\
move /Y *.pgp H:\ftp\cxc\archive\PayFlex\encrypted\in\claims\PayFlex
 


:PayFlex_Error
cd H:\cxc



:PayFlex_End
cd H:\cxc



