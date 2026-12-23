@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call PayFlexExtract_SetEnv.cmd


call PayFlexExtract_Backup_DB.cmd

call PayFlexExtract_Zip_DBBackup.cmd

call PayFlexExtract_Archive_DBBackup_Zip.cmd
