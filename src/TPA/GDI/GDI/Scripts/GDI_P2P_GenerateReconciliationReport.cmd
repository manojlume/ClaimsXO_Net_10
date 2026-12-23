@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd


CXCEngine.exe GDI_ReconReportGen GDI_ReconReportGen
goto GDIEND


:GDIEND
