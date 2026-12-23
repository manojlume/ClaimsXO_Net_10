rem NOTE: this file (MSBuild.cmd) is in the parent of bin folder
@echo off
set msBuildExeWithPath="C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"

rem DO NOT MODIFY FOLLOWING
set contentSyncExeFileNameWithRelativePath="lib\ContentSync.exe"
set bulkFileChangerFileNameWithRelativePath="lib\BulkFileChanger\BulkFileChanger.exe"
set binOldTimestampFolderName="binoldtimestamp"

echo Removing binoldtimestamp folder
rmdir /s /q %binOldTimestampFolderName%
if errorlevel 1 goto BUILDERROR

echo Copying file from bin to binoldtimestamp folder
%contentSyncExeFileNameWithRelativePath% bin %binOldTimestampFolderName% -c -u -n
if errorlevel 1 goto BUILDERROR

echo Changing time attribute and making files read only 
%bulkFileChangerFileNameWithRelativePath% /ChangeTimeAttr %binOldTimestampFolderName% "*" 0 1
if errorlevel 1 goto BUILDERROR

echo Starting Msbuild process using project file in binOldTimestamp Folder
%msBuildExeWithPath% ".\\%binOldTimestampFolderName%\\CXC.ClaimsXO.Build.proj"


pause
goto BUILDEND

:BUILDERROR
echo Error

:BUILDEND

