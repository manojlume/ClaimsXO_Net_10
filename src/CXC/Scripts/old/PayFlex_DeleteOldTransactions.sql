SET QUOTED_IDENTIFIER ON
GO
 
-- delete all transactions before 2016 
delete from DebitCardTransaction where status is null and TransactionDate<'20160101'
GO
