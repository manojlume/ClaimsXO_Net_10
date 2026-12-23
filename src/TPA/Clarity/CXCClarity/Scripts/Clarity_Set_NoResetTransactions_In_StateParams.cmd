@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call Clarity_SetEnv.cmd


set stateParamsXmlWithPath=Clarity\config\StateParams.xml
set stateParamsXmlTemplateWithPath=Clarity\config\StateParamsTemplate.xml


del /f !stateParamsXmlWithPath!
for /f "tokens=* delims=" %%f in ('type !stateParamsXmlTemplateWithPath!') do call :DOREPLACE "%%f"
if errorlevel 1 goto ERRORUPDATINGSTATEPARAMS
echo Reset flag in StateParams has been set to False
goto TPAEND



:DOREPLACE
set INPUT=%*
rem set OUTPUT=%INPUT:<RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS>True</RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS>=<RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS>False</RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS>%
rem SET OUTPUT=!INPUT:^<RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>%CXC_RESET_TXNS%^</RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>=^<RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>%CXC_NORESET_TXNS%^</RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>!
set OUTPUT=!INPUT:^<RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>%CXC_RESET_TXNS_IN_STATEPARAMS%^</RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>=^<RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>%CXC_NORESET_TXNS_IN_STATEPARAMS%^</RESET_ALL_UNSUBSTANTIATED_TRANSACTIONS^>!

for /f "tokens=* delims=" %%g in ('echo %OUTPUT%') do echo.%%~g>>!stateParamsXmlWithPath!
exit /b
 



:ERRORUPDATINGSTATEPARAMS
echo Error setting Reset flag in StateParams has been set to False
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to modify %TPA_ID% State Params" -m "Error setting Reset flag in StateParams to False" !CXC_SMTP_CONN_STRING!
goto TPAEND	



:TPAEND
