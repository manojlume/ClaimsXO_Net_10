SET QUOTED_IDENTIFIER ON
GO
 
-- delete all plans before last year 
delete from Eligibility where TPAId='$(TpaId)' and  datepart(year, graceperiodenddate) < (datepart(year, dateadd(year, -1, getdate())))
GO
