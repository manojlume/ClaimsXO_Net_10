SET QUOTED_IDENTIFIER ON
GO

delete from SubstantiatedTransactionsData where id in
(	select id from WorkflowIdsInProgress where SourceTable = 'SubstantiatedTransactionsData'
)
