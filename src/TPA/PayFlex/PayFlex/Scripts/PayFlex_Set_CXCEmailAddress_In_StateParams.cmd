@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlex_SetEnv.cmd


set stateParamsXmlWithPath=PayFlex\config\StateParams.xml
set stateParamsXmlTemplateWithPath=PayFlex\config\StateParamsTemplate.xml


del /f !stateParamsXmlWithPath!
for /f "tokens=* delims=" %%f in ('type !stateParamsXmlTemplateWithPath!') do call :DOREPLACE "%%f"
if errorlevel 1 goto ERRORUPDATINGSTATEPARAMS
echo Set email addresses in StateParams to CXC email addresses
goto TPAEND



:DOREPLACE
set INPUT=%*
rem set OUTPUT=%INPUT:<TO_ADDR>alerts@cxcnetwork.com, cweidemann@payflex.com, MuzioC@aetna.com</TO_ADDR>=<TO_ADDR>alerts@cxcnetwork.com</TO_ADDR>%
rem set OUTPUT=%INPUT:!CXC_TPA_TO_EMAIL_ADDRESSES_NODE_IN_STATEPARAMS!=<TO_ADDR>alertsqa@cxcnetwork.com</TO_ADDR>%
set OUTPUT=!INPUT:^<TO_ADDR^>%CXC_TPA_EMAIL_ADDRESSES_IN_STATEPARAMS%^</TO_ADDR^>=^<TO_ADDR^>%CXC_CXC_EMAIL_ADDRESS_IN_STATEPARAMS%^</TO_ADDR^>!
for /f "tokens=* delims=" %%g in ('echo %OUTPUT%') do echo.%%~g>>!stateParamsXmlWithPath!
exit /b
 




:ERRORUPDATINGSTATEPARAMS
echo Error setting email addresses in StateParams to CXC email addresses
%CXC_SENDEMAIL_EXE_WITH_PATH% -f %CXC_FROM_EMAIL_ADDRESS%  -t %CXC_TO_EMAIL_ADDRESS% -u "%CXC_ENV_NAME%: Error - Unable to modify %TPA_ID% State Params" -m "Error setting email addresses in StateParams to CXC email addresses" !CXC_SMTP_CONN_STRING!
goto TPAEND	



:TPAEND
