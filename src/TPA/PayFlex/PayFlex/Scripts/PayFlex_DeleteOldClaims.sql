SET QUOTED_IDENTIFIER ON
GO
 
-- delete all claims before last year 
delete from Claim where TPAId='PayFlex' 
and (Processed is null  or Processed='ZEROAMT')
and datepart(year, ServiceFrom) < (datepart(year, dateadd(year, -1, getdate())))
GO
