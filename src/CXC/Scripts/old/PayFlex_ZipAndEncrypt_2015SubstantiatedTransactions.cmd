cd H:\ftp\PayFlex\fromCXC\2015\transactions

if errorlevel 1 goto PayFlex_Error

del *.gz
del *.pgp

rem H:\bin\7zip\7z.exe a -tgzip
rem gpg --trust-model always    --encrypt  -files *.gz   --passphrase Payflex123  --recipient edimail@payflex.com 
rem del *.gz
rem copy /Y *.pgp H:\ftp\PayFlex\fromCXC\transactions\encrypted
rem move /Y *.pgp HH:\ftp\cxc\archive\PayFlex\encrypted\out\transactions


for %%i in (*.psv) do (
     H:\bin\7zip\7z.exe a -tgzip %%i.gz %%i
	 gpg --trust-model always  --output %%i.gz.pgp --encrypt --recipient edimail@payflex.com %%i.gz
	 del %%i.gz
	 
	 copy /Y *.pgp H:\ftp\PayFlex\fromCXC\2015\transactions\encrypted
	 move /Y *.pgp H:\ftp\cxc\archive\PayFlex\2015\encrypted\out\transactions
	 move /Y %%i H:\ftp\PayFlex\fromCXC\2015\transactions\backup\
)


:PayFlex_Error
cd H:\cxc



:PayFlex_End
cd H:\cxc

