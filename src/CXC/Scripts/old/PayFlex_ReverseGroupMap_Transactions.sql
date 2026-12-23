SET QUOTED_IDENTIFIER ON
GO
 
update DebitCardTransaction set EIN = (select distinct GroupId from GroupMap where TPAId='PayFlex' and CarrierId = 'PayFlex' and EIN=DebitCardTransaction.EIN)
where TPAId='PayFlex'
and Status is null 
and exists (select 1 from GroupMap where TPAId='PayFlex' and CarrierId = 'PayFlex' and EIN=DebitCardTransaction.EIN)
GO 