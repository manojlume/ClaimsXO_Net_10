SET QUOTED_IDENTIFIER ON
GO


insert into PurgeTemp 
select 'Claim', c.Id, null
from Claim c
where datepart(year, ServiceFrom) <= $(PurgeYear) 
and c.ClaimNumber + '_' + c.CarrierId + '_' + convert(nvarchar, c.CrossoverDate, 112) in
	(	select value from PurgeTemp where tablename = 'ConsolidatedClaim'
	)
and c.Processed = 'consolidated'
