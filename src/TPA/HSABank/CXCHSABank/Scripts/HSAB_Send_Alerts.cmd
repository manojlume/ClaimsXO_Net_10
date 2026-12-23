@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd


CXCEngine.exe HSAB_AlertGen HSAB_AlertGen