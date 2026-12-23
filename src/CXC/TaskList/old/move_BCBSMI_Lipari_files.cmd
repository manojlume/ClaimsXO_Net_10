@echo on
SETLOCAL ENABLEDELAYEDEXPANSION

cd \ftp\BCBSMI
IF NOT EXIST *_Lipari_*.dat GOTO tspend

for %%i in (*_Lipari_*.dat) do (
move /Y %%i lipari
)
goto tspend
:tsperror
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Error moving BCBSMI Lipari files" -m "Error moving BCBSMI Lipari files" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:tspend
cd \bin\winscp
