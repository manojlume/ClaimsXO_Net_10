SET QUOTED_IDENTIFIER ON
GO

-- this is done to reset the RGM for Boeing and other HCSC EINs in non-HCSC claim feeds 
update Claim set EIN=GroupId, GroupId=EIN 
where TPAId='PayFlex'
and processed is null
and carrierId != 'HCSC'
and EIN in (select distinct GroupId from GroupMap where TPAId='PayFlex' and CarrierId='HCSC') 
GO 