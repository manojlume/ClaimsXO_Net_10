SET QUOTED_IDENTIFIER ON
GO
 
-- For Quest claims from Other Carriers.

update Claim set GroupId=EIN, EIN = (select distinct GroupId from GroupMap where TPAId='PayFlex' and CarrierId='PAYFLEX' and EIN=Claim.EIN)
where TPAId= 'PayFlex' 
and CrossOverDate = CONVERT(varchar(10),GETDATE(),101)
and Program = 'PAYFLEX' 
and EIN = '131754'  -- This may have to be removed later as we get claims for other employers. Currently this is only for Quest.
and Processed is null
GO
