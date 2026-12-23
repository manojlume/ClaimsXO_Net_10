SET QUOTED_IDENTIFIER ON
GO


insert into PurgeTemp 
select 'ConsolidatedClaim', cc.Id, ClaimNumber + '_' + CarrierId + '_' + convert(nvarchar, cc.CrossoverDate, 112)
from ConsolidatedClaim cc
where datepart(year, ServiceFrom) <= $(PurgeYear) 
and cc.id not in
(	select ConsolidatedClaimId from SubstantiatedTransaction 
	where TPATransactionId in 
		(	select TPATransactionId from DebitCardTransaction 
			where datepart(year, TransactionDate) > $(PurgeYear) 
		)
)
