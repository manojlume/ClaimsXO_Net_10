SET QUOTED_IDENTIFIER ON
GO

delete top ($(BatchSize)) from ClaimsData where id in
(	select id from WorkflowIdsInProgress where SourceTable = 'CC_ClaimsData'
)
