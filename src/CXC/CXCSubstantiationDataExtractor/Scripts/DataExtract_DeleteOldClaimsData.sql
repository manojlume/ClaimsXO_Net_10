SET QUOTED_IDENTIFIER ON
GO
 
-- delete all claims before last year 
delete from ClaimsData where TPAId='$(TpaId)' 
and [Status]='ZEROAMT' 
and datepart(year, ServiceFrom) < (datepart(year, dateadd(year, -$(YearsPrior), getdate())))
GO