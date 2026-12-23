@echo off
cd \ftp\unity
rem ren *.gpg *.txt.gpg
echo unityhealth1|\bin\gnu\gnupg\gpg2.exe --batch --passphrase-fd 0 --decrypt-files *.gpg
move /Y *.gpg encrypted
cd \bin\winscp