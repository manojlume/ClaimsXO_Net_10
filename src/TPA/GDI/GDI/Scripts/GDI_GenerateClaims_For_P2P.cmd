@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

CXCEngine.exe GDI_P2PClaimGen GDI_P2PClaimGen
goto GDIEND


:GDIEND
