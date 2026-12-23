SET QUOTED_IDENTIFIER ON
GO

insert into WorkflowIdsInProgress 
select c.TPAId, c.Id, 'C_ClaimsData'
from ClaimsData c
where datepart(year, ServiceFrom) <= $(PurgeYear)
and c.SourceTable = 'Claim'

 