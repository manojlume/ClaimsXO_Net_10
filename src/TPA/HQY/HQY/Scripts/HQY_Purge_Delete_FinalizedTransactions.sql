SET QUOTED_IDENTIFIER ON
GO

delete top ($(BatchSize)) from FinalizedTransaction 
where datepart(year, CrossoverDate) <= $(PurgeYear) 
