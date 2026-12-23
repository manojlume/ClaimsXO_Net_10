SET QUOTED_IDENTIFIER ON
GO

insert into PurgeTemp 
select 'SubstantiatedTransaction', st.Id, null
from SubstantiatedTransaction st
where TPATransactionId in
	(	select TPATransactionId from DebitCardTransaction
		where datepart(year, TransactionDate) <= $(PurgeYear) 
	)
and ConsolidatedClaimId in 
	(	select id from ConsolidatedClaim 
		where datepart(year, ConsolidatedClaim.ServiceFrom) <= $(PurgeYear)
	)
