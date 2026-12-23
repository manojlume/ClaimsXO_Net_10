SET QUOTED_IDENTIFIER ON
GO
 
update Eligibility set EIN = (select distinct GroupId from GroupMap where TPAId='PayFlex' and CarrierId = 'PayFlex' and EIN=Eligibility.EIN)
where TPAId='PayFlex'
and FilterType='Substantiation'
and exists (select 1 from GroupMap where TPAId='PayFlex' and CarrierId = 'PayFlex' and EIN=Eligibility.EIN)
GO 