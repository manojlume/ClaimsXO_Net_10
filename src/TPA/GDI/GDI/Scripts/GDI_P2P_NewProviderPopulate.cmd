@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

CXCEngine.exe GDI_NewProviderPopulate GDI_NewProviderPopulate
goto GDIEND


:GDIEND

