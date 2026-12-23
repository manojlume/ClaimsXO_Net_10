@echo off
cd \ftp\flexcorp\ghc
echo unityhealth1|\bin\gnu\gnupg\gpg2.exe --batch --passphrase-fd 0 --decrypt-files *.gpg
move /Y *.gpg encrypted
for %%i in (*.csv) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t Diana.Norris@tasconline.com -u "GHC File available for download" -m "GHC file %%i available in the ftp ghc folder. Please download and delete." -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
)
cd \bin\winscp