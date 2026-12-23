rem @echo off
F:

cd F:\SqlServerAgent\dbbackup\cxc
for %%i in (*.bak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni.7z %%i
	del /F /Q %%i
)
for %%i in (*.wbak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni_w.7z %%i
	del /F /Q %%i
)
forfiles /P . /m *.7z /c "cmd /c del @file" /d -7




cd F:\SqlServerAgent\dbbackup\cxcweb
for %%i in (*.bak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni.7z %%i
	del /F /Q %%i
)
for %%i in (*.wbak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni_w.7z %%i
	del /F /Q %%i
)
forfiles /P . /m *.7z /c "cmd /c del @file" /d -7




cd F:\SqlServerAgent\dbbackup\paymentgateway
for %%i in (*.bak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni.7z %%i
	del /F /Q %%i
)
for %%i in (*.wbak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni_w.7z %%i
	del /F /Q %%i
)
forfiles /P . /m *.7z /c "cmd /c del @file" /d -7




cd F:\SqlServerAgent\dbbackup\eligibilityxo
for %%i in (*.bak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni.7z %%i
	del /F /Q %%i
)
for %%i in (*.wbak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni_w.7z %%i
	del /F /Q %%i
)
forfiles /P . /m *.7z /c "cmd /c del @file" /d -7




cd F:\SqlServerAgent\dbbackup\dbdeploy
for %%i in (*.bak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni.7z %%i
	del /F /Q %%i
)
for %%i in (*.wbak) do (
	D:\bin\7zip\7z.exe a -t7z %%~ni_w.7z %%i
	del /F /Q %%i
)
forfiles /P . /m *.7z /c "cmd /c del @file" /d -7

D:
cd D:\scripts


