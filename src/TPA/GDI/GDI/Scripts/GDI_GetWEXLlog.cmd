@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd


%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\GDI_check_wex_winscp.txt /log=%CXC_APP_FOLDER%\log\GDIBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log
if errorlevel 1 goto GDIERROR

%CXC_WINSCP_COM_WITH_PATH% /script=%CXC_APP_FOLDER%\GDI_wex_winscp.txt /log=%CXC_APP_FOLDER%\log\GDIBatchOutputWinSCP_%date:~10,4%%date:~4,2%%date:~7,2%.log


for %%i in (\ftp\banks\wex\*.csv) do (
%CXC_SENDEMAIL_EXE_WITH_PATH%  -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "WEX File downloaded" -m "WEX file %%i downloaded" !CXC_SMTP_CONN_STRING! 
)

goto GDIEND


:GDIERROR
%CXC_SENDEMAIL_EXE_WITH_PATH% -f alerts@cxcnetwork.com -t alerts@cxcnetwork.com -u "Problem logging into WEX" -m "Problem logging into WEX" !CXC_SMTP_CONN_STRING! 


:GDIEND
