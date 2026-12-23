@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion

set cxc_temp_folder=temp
set tempFileNameWithPath=!cxc_temp_folder!\checkS3Files.txt
set cxc_send_email_exe_with_path="D:\bin\sendEmail.exe"
set cxc_from_email_address=alerts@cxcnetwork.com
set cxc_to_email_address=alerts@cxcnetwork.com


rem Archiving compressed XO database backups
:ARCHIVEXO
echo started XO archive
set dbBackupZipFolder=F:\SqlServerAgent\dbbackup\cxc
set archiveOption=XO
set db_s3_bucket=xodb_prod
goto ARCHIVEZIP

:ARCHIVEXOCOMPLETE
echo XO DBBackup Zips Archived
%cxc_send_email_exe_with_path% -f %cxc_from_email_address%  -t %cxc_to_email_address% -u "%archiveOption%: Archived XO DB zips" -m "Archived XO DB zips" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes




rem Archiving compressed XOWeb database backups
:ARCHIVEXOWEB
echo started XOWeb archive
set dbBackupZipFolder=F:\SqlServerAgent\dbbackup\cxcweb
set archiveOption=XOWeb
set db_s3_bucket=xodb_prod
goto ARCHIVEZIP

:ARCHIVEXOWEBCOMPLETE
echo XOWeb DBBackup Zips Archived
%cxc_send_email_exe_with_path% -f %cxc_from_email_address%  -t %cxc_to_email_address% -u "%archiveOption%: Archived XOWeb DB zips" -m "Archived XOWeb DB zips" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes




rem Archiving compressed PaymentGateway database backups
:ARCHIVEPAYMENTGATEWAY
echo started PaymentGateway archive
set dbBackupZipFolder=F:\SqlServerAgent\dbbackup\paymentgateway
set archiveOption=PaymentGateway
set db_s3_bucket=paymentgateway_prod/archive/db
goto ARCHIVEZIP

:ARCHIVEPAYMENTGATEWAYCOMPLETE
echo PaymentGateway DBBackup Zips Archived
%cxc_send_email_exe_with_path% -f %cxc_from_email_address%  -t %cxc_to_email_address% -u "%archiveOption%: Archived PaymentGateway DB zips" -m "Archived PaymentGateway DB zips" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes



rem Archiving compressed EligibilityXO database backups
:ARCHIVEELIGIBILITYXO
echo started EligibilityXO archive
set dbBackupZipFolder=F:\SqlServerAgent\dbbackup\eligibilityxo
set archiveOption=EligibilityXO
set db_s3_bucket=xodb_prod/eligibilityXO
goto ARCHIVEZIP

:ARCHIVEELIGIBILITYXOCOMPLETE
echo EligibilityXO DBBackup Zips Archived
%cxc_send_email_exe_with_path% -f %cxc_from_email_address%  -t %cxc_to_email_address% -u "%archiveOption%: Archived EligibilityXO DB zips" -m "Archived EligibilityXO DB zips" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes



rem Archiving compressed DbDeploy database backups
:ARCHIVEDBDEPLOY
echo started DbDeploy archive
set dbBackupZipFolder=F:\SqlServerAgent\dbbackup\dbdeploy
set archiveOption=DBDeploy
set db_s3_bucket=xodb_prod
goto ARCHIVEZIP

:ARCHIVEDBDEPLOYCOMPLETE
echo DbDeploy DBBackup Zips Archived
%cxc_send_email_exe_with_path% -f %cxc_from_email_address%  -t %cxc_to_email_address% -u "%archiveOption%: Archived DbDeploy DB zips" -m "Archived DbDeploy DB zips" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes






goto ARCHIVEEND




:ARCHIVEZIP
for %%i in (!dbBackupZipFolder!\*.7z) do (
	set compressedFileNameWithExtension=%%~nxi
	set compressedFileNameWithPath=%%i 
	
	echo archiving !compressedFileNameWithPath!  ...

	rem this will only work if AWS CLI is already configured 
	aws s3 cp !compressedFileNameWithPath!  s3://!db_s3_bucket!/ 
	if errorlevel 1 goto ARCHIVEFAILED
	echo archived !compressedFileNameWithPath!   
	
	
	del /f !tempFileNameWithPath!
	rem this will only work if AWS CLI is already configured 
	aws s3 ls s3://!db_s3_bucket!/  | find /I "!compressedFileNameWithExtension!" > !tempFileNameWithPath!
	
	
	findstr "!compressedFileNameWithExtension!" !tempFileNameWithPath!
	if errorlevel 1 goto ZIPNOTARCHIVED
	del /f "!compressedFileNameWithPath!"
	echo deleted !compressedFileNameWithPath! 
	echo DBBackup Zip Archived

)
if "!archiveOption!" == "XO" (
	goto ARCHIVEXOCOMPLETE
)

if "!archiveOption!" == "XOWeb" (
	goto ARCHIVEXOWEBCOMPLETE
)

if "!archiveOption!" == "PaymentGateway" (
	goto ARCHIVEPAYMENTGATEWAYCOMPLETE
)


if "!archiveOption!" == "EligibilityXO" (
	goto ARCHIVEELIGIBILITYXOCOMPLETE
)

if "!archiveOption!" == "DBDeploy" (
	goto ARCHIVEDBDEPLOYCOMPLETE
)


:ARCHIVEFAILED
echo DBBackup Zip Archive Failed
%cxc_send_email_exe_with_path% -f %cxc_from_email_address%  -t %cxc_to_email_address% -u "%archiveOption%: Error - Unable to archive DBBackup Zip" -m "Unable to archive DB backup zip file" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto ARCHIVEEND



:ZIPNOTARCHIVED
echo !rarFileNameWithPath!  not found in archive
%cxc_send_email_exe_with_path% -f %cxc_from_email_address%  -t %cxc_to_email_address% -u "%archiveOption%: Error - Unable to archive DBBackup Zip File" -m "DBBackup Zip File Not Found in Archive" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes
goto ARCHIVEEND

 
:ARCHIVEEND
 




