SET QUOTED_IDENTIFIER ON
GO

insert into WorkflowIdsInProgress 
select c.TPAId, c.Id, 'CC_ClaimsData'
from ClaimsData c
where datepart(year, ServiceFrom) <= $(PurgeYear)
and c.SourceTable = 'ConsolidatedClaim'
and c.cxcid not in
	(	select ClaimId from SubstantiatedTransactionsData
		where datepart(year, TransactionDate) > $(PurgeYear)
	)

