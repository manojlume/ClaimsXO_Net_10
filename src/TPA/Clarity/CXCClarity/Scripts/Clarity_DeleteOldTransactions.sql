SET QUOTED_IDENTIFIER ON
GO
 
-- delete all transactions prior to 1 year ago
delete from DebitCardTransaction where TPAId='Clarity' and Status is null and datepart(year, TransactionDate) < (datepart(year, dateadd(year, -1, getdate())))
GO
