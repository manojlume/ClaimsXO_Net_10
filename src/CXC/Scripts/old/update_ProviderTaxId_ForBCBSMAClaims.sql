SET QUOTED_IDENTIFIER ON
GO
update Claim set ProviderId= 'MA-CXC-' + ltrim(str(ID,10,0))
from Claim 
where TPAId='TASC'
and CarrierId='BCBSMA'
and Processed is null
and ProviderId is null
GO




