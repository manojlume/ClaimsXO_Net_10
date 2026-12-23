@echo off
setlocal EnableDelayedExpansion

cd \ftp\flexcorp\humana
IF NOT EXIST *.txt GOTO END

for %%i in (*.txt) do (
	set FileDate=%%~ti
	set newName=%%~ni_!FileDate:~6,4!!FileDate:~0,2!!FileDate:~3,2!.txt
	ren %%i !newName!
	rem move /Y !newName! hold
)


:END
ENDLOCAL
cd \bin\winscp

