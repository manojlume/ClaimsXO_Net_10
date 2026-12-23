SET QUOTED_IDENTIFIER ON
GO
 
-- delete all transactions before last year 
delete from DebitCardTransaction where TPAId='$(TpaId)' and Status is null 
and datepart(year, TransactionDate) < (datepart(year, dateadd(year, -1, getdate()))) 
GO
