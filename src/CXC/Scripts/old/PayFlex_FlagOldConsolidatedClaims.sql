SET QUOTED_IDENTIFIER ON
GO
 
-- flag all consolidatedclaims before 2015 
update ConsolidatedClaim set Status='OLD', LastUpdatedDate=getDate() where TPAId='PayFlex' and Status is null and ServiceFrom < '20160101'
GO
