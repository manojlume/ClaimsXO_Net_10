SET QUOTED_IDENTIFIER ON
GO


insert into PurgeTemp 
select 'DebitcardTransaction', dt.Id, null
from DebitcardTransaction dt
where datepart(year, TransactionDate) <= $(PurgeYear) 
and TPATransactionId not in
	(	select TPATransactionId from SubstantiatedTransaction 
		where ConsolidatedClaimId in 
			(	select id from ConsolidatedClaim 
				where datepart(year, ConsolidatedClaim.ServiceFrom) > $(PurgeYear)
			)
	)
