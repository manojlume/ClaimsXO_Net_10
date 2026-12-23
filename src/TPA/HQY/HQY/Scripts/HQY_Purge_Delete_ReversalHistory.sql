SET QUOTED_IDENTIFIER ON
GO

delete top ($(BatchSize)) from ReversalHistory 
where datepart(year, ReversalDateTime) <= $(PurgeYear) 
