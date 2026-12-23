SET QUOTED_IDENTIFIER ON
GO

delete from TransactionsData where id in
(	select id from WorkflowIdsInProgress where SourceTable = 'TransactionsData'
)