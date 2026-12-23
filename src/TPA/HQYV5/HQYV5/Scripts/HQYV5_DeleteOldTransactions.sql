SET QUOTED_IDENTIFIER ON
GO
 
-- delete all transactions prior to 2 years ago
delete from DebitCardTransaction where TPAId='HQYV5' and Status is null and datepart(year, TransactionDate) < (datepart(year, dateadd(year, -2, getdate())))
GO
