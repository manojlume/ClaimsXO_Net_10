update Claim 
set ProviderName = replace(ProviderName,'"', '')
where TPAID='PayFlex' and charindex('"', ProviderName) <> 0
go

update Claim 
set ProviderFirstName = replace(ProviderFirstName,'"', '')
where TPAID='PayFlex' and charindex('"', ProviderFirstName) <> 0
go

update Claim 
set ProviderLastName = replace(ProviderLastName,'"', '')
where TPAID='PayFlex' and charindex('"', ProviderLastName) <> 0
go

update Claim 
set RenderingProviderFirstName = replace(RenderingProviderFirstName,'"', '')
where TPAID='PayFlex' and charindex('"', RenderingProviderFirstName) <> 0
go

update Claim 
set RenderingProviderLastName = replace(RenderingProviderLastName,'"', '')
where TPAID='PayFlex' and charindex('"', RenderingProviderLastName) <> 0
go


update ConsolidatedClaim 
set ProviderName = replace(ProviderName,'"', '')
where TPAID='PayFlex' and charindex('"', ProviderName) <> 0
go


update DebitCardTransaction 
set ProviderName = replace(ProviderName,'"', '')
where TPAID='PayFlex' and charindex('"', ProviderName) <> 0
go



---------------------------------------------------------------------------------------
--------------------- Run following sqls on extract db --------------------------------
---------------------------------------------------------------------------------------

-- use xos_portal

--UPDATE ClaimsData 
--SET ProviderFirstName = REPLACE(ProviderFirstName,'"', '')
--WHERE TPAID='PayFlex' and CHARINDEX('"', ProviderFirstName) <> 0

--UPDATE ClaimsData 
--SET ProviderLastName = REPLACE(ProviderLastName,'"', '')
--WHERE TPAID='PayFlex' and CHARINDEX('"', ProviderLastName) <> 0

--UPDATE ClaimsData 
--SET ProviderName = REPLACE(ProviderName,'"', '')
--WHERE TPAID='PayFlex' and CHARINDEX('"', ProviderName) <> 0

--UPDATE TransactionsData 
--SET ProviderName = REPLACE(ProviderName,'"', '')
--WHERE TPAID='PayFlex' and CHARINDEX('"', ProviderName) <> 0
