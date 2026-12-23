@echo off
SETLOCAL ENABLEDELAYEDEXPANSION
cd \ftp\ihs
IF NOT EXIST *.txt GOTO END
for %%i in (*.txt) do (
   Set fileName=%%i
   Set fileDate=%%~ti
   ren !fileName! %%~ni_!fileDate:~6,4!!fileDate:~0,2!!fileDate:~3,2!_iowahs.txt
)
IF NOT EXIST pypdc*.txt GOTO END
move /Y pypdc*.txt depcare
:END
cd \bin\winscp
