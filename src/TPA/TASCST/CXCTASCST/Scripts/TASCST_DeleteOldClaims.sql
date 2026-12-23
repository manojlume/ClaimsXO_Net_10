SET QUOTED_IDENTIFIER ON
GO
 
-- delete all claims before last year 
delete from Claim where TPAId='$(TpaId)' 
and (Processed is null  or Processed='ZEROAMT')
and datepart(year, ServiceFrom) < (datepart(year, dateadd(year, -1, getdate()))) 
GO
