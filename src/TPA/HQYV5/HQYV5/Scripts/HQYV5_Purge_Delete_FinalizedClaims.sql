SET QUOTED_IDENTIFIER ON
GO

delete top ($(BatchSize)) from FinalizedClaim 
where datepart(year, CrossoverDate) <= $(PurgeYear) 
 
