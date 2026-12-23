
update claim set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'
update ConsolidatedClaim set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'
update SubstantiatedTransaction set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'
update feed set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'


---------------------------------------------------------------------------------------
--------------------- Run following sqls on extract db --------------------------------
---------------------------------------------------------------------------------------

-- use xos_portal
-- update CarrierData set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'
-- update ClaimsAuditReportFeedsData set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'
-- update ClaimsData set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'
-- update FeedsData set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'
-- update SubstantiatedTransactionsData set CarrierId = 'HCSCCC' where CarrierId = 'HCSC'

