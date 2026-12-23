@echo off
echo %DATE%_%TIME%: Running %~n0
setlocal enableextensions enabledelayedexpansion
call SetEnv.cmd

CXCEngine.exe GDI_ApprovedClaimIns GDI_ApprovedClaimIns
CXCEngine.exe GDI_ApprovedClaimValidate GDI_ApprovedClaimValidate
CXCEngine.exe GDI_ApprovedClaimMatch GDI_ApprovedClaimMatch
CXCEngine.exe GDI_ProviderCheck GDI_ProviderCheck
CXCEngine.exe GDI_GenerateInvoice GDI_GenerateInvoice
CXCEngine.exe GDI_PaymentRequest GDI_PaymentRequest
CXCEngine.exe GDI_SendPaymentNotification GDI_SendPaymentNotification

call GDI_GeneratePdfFiles.cmd

CXCEngine.exe  GDI_ArchivePaymentNotification GDI_ArchivePaymentNotification

rem CXCEngine.exe GDI_ProviderPaymentAudit GDI_ProviderPaymentAudit

goto GDIEND


:GDIEND
