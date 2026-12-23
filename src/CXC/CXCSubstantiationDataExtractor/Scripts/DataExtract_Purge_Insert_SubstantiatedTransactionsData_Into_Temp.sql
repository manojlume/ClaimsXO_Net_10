SET QUOTED_IDENTIFIER ON
GO

insert into WorkflowIdsInProgress
select st.TPAId, st.Id, 'SubstantiatedTransactionsData'
from SubstantiatedTransactionsData st
where datepart(year, TransactionDate) <= $(PurgeYear)
and datepart(year, ServiceDate) <= $(PurgeYear)

