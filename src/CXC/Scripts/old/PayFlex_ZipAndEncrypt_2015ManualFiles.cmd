cd H:\ftp\PayFlex\fromCXC\2015\manual

if errorlevel 1 goto PayFlex_Error

del *.gz
del *.pgp



for %%i in (*.csv) do (
     H:\bin\7zip\7z.exe a -tgzip %%i.gz %%i
	 gpg --trust-model always  --output %%i.gz.pgp --encrypt --recipient edimail@payflex.com %%i.gz
	 del %%i.gz
	 
	 copy /Y *.pgp H:\ftp\PayFlex\fromCXC\2015\manual\encrypted
	 move /Y *.pgp H:\ftp\cxc\archive\PayFlex\2015\encrypted\out\manual
	 move /Y %%i H:\ftp\PayFlex\fromCXC\2015\manual\backup\
)


:PayFlex_Error
cd H:\cxc



:PayFlex_End
cd H:\cxc

