@echo off
rem This should be run early morning to clean up the filter file folder in case TASC sends us more than one file.
cd \ftp\tasc\WI\xofilter
move /Y *.xml \ftp\cxc\archive\in\xofilter
cd \bin\winscp