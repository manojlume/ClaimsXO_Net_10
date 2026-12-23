@echo off
cd \ftp\bcbsma
IF NOT EXIST *.xml \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u WARNING: BCBSMA File NOT downloaded -m BCBSMA file NOT downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
cd \bin\winscp
