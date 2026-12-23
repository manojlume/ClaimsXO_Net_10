SET QUOTED_IDENTIFIER ON
GO
 
-- delete all claims prior to 2 years ago. 
delete from Claim where TPAId='HQYV5' 
and (Processed is null  or Processed='ZEROAMT')
and datepart(year, ServiceFrom) < (datepart(year, dateadd(year, -2, getdate())))
GO
