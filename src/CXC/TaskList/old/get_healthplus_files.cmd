rem @echo off
SETLOCAL ENABLEDELAYEDEXPANSION
cd \ftp\hplus
IF NOT EXIST TASC* GOTO END
for %%i in (TASC*.txt) do (
   Set fileName=%%i
   ren !filename! HlthPlus_TASC_!fileName:~4!
)
:END
cd \bin\winscp
