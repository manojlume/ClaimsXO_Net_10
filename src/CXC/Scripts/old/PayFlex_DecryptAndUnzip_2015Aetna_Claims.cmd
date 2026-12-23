
cd H:\ftp\PayFlex\2015\toCXC\claims\Aetna\encrypted

if errorlevel 1 goto PayFlex_Error

del *.gz
del *.psv
 

 
gpg --trust-model always    --decrypt-files *.pgp   --passphrase Payflex123  --recipient edimail@payflex.com 
H:\bin\7zip\7z.exe x *.gz
del *.gz
move /Y *.txt H:\ftp\PayFlex\2015\toCXC\claims\Aetna\
move /Y *.pgp H:\ftp\cxc\archive\PayFlex\2015\encrypted\in\claims\Aetna
 


:PayFlex_Error
cd H:\cxc



:PayFlex_End
cd H:\cxc



