rem @echo off
rem Check is BCBSMA ftp connection is working
winscp.com /script=check_bcbsma_winscp.txt /log=log\bcbsma_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto bcbsmaerror
winscp.com /script=bcbsma_winscp.txt /log=log\bcbsma_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\bcbsma
IF NOT EXIST *xml GOTO END
rem for %%i in (Claim_x_Change.xml) do set FileDate=%%~ti
rem for %%i in (Claim_x_Change.xml) do rename %%i %%~ni_%FileDate:~6,4%%FileDate:~0,2%%FileDate:~3,2%_bcbsma.xml
for %%i in (*.xml) do \bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com  claimconnex@tasconline.com -u BCBSMA File downloaded -m BCBSMA file %%i downloaded -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes 
:END
cd \bin\winscp
goto bcbsmaend
:bcbsmaerror
\bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "Problem logging into BCBSMA" -m "Problem logging into BCBSMA" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:bcbsmaend
