SET QUOTED_IDENTIFIER ON
GO
 
-- delete all claims prior to 1 year ago. 
delete from Claim where TPAId='Clarity' 
and (Processed is null  or Processed='ZEROAMT')
and datepart(year, ServiceFrom) < (datepart(year, dateadd(year, -1, getdate())))
GO
