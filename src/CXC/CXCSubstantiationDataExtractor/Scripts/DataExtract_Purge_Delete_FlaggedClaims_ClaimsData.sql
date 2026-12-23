SET QUOTED_IDENTIFIER ON
GO

delete from ClaimsData where id in
(	select id from WorkflowIdsInProgress where SourceTable = 'C_ClaimsData'
)
