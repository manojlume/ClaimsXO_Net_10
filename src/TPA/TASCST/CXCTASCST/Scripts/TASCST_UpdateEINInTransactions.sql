SET QUOTED_IDENTIFIER ON
GO
 
-- update EIN in Transactions to remove all hypens
update DebitCardTransaction
set EIN = REPLACE(EIN, '-', '') from DebitCardTransaction
where Status is NULL
GO
