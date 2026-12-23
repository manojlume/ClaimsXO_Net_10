SET QUOTED_IDENTIFIER ON
GO


insert into PurgeTemp 
select 'NCClaim', c.Id, null
from Claim c
where datepart(year, ServiceFrom) <= $(PurgeYear) 
and c.Processed <> 'consolidated'
