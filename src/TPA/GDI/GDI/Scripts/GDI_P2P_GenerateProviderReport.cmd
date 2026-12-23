@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd


CXCEngine.exe ProviderReportGen ProviderReportGen
sqlcmd !CXC_SQL_CMD_CONN_STRING! -i GDI_Update_ProviderFaxNumber.sql