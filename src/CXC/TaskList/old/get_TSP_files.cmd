@echo on
SETLOCAL ENABLEDELAYEDEXPANSION
rem Check if the ftp connection is working.
winscp.com /script=check_tsp_winscp.txt /log=log\tsp_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto tsperror
winscp.com /script=tsp_winscp.txt /log=log\tsp_%date:~10,4%%date:~4,2%%date:~7,2%.log
cd \ftp\tsp
IF NOT EXIST *.csv GOTO tspend
for %%i in (*.csv) do (
   Set fileName=%%i
   Set fileDate=%%~ti
   ren !fileName! %%~ni_!fileDate:~6,4!!fileDate:~0,2!!fileDate:~3,2!_!fileDate:~11,2!!fileDate:~14,2!!fileDate:~17,2!_tsp.csv
)
for %%i in (*.csv) do (
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "TSP File downloaded" -m "TSP file %%i downloaded" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
move /Y %%i to_cxc
)
goto tspend
:tsperror
\bin\sendEmail.exe -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into TSP" -m "Problem logging into TSP" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
:tspend
cd \bin\winscp
