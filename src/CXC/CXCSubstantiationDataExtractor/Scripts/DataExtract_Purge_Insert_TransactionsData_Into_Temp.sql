SET QUOTED_IDENTIFIER ON
GO

insert into WorkflowIdsInProgress 
select t.TPAId, t.Id, 'TransactionsData'
from TransactionsData t
where datepart(year, TransactionDate) <= $(PurgeYear)
and TPATransactionId not in
	(	select TPATransactionId from SubstantiatedTransactionsData 
		where datepart(year, ServiceDate) > $(PurgeYear)
	)

