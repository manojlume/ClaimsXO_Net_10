@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

CXCEngine.exe GDI_ProviderReCheck GDI_ProviderReCheck
CXCEngine.exe GDI_GenerateInvoice GDI_GenerateInvoice
CXCEngine.exe GDI_PaymentRequest GDI_PaymentRequest
CXCEngine.exe GDI_SendPaymentNotification GDI_SendPaymentNotification

call GDI_GeneratePdfFiles.cmd

CXCEngine.exe  GDI_ArchivePaymentNotification GDI_ArchivePaymentNotification

rem CXCEngine.exe GDI_ProviderPaymentAudit GDI_ProviderPaymentAudit

goto GDIEND


:GDIEND
