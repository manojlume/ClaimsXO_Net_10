SET QUOTED_IDENTIFIER ON
GO

update Claim set TargetSystem='PP' 
where TPAId='GDI' 
and CarrierId='HPHC' 
and Processed is null
and not exists ( select id from Client where Client.TPAId='GDI' and Client.CarrierId='HPHC' and Client.EIN=Claim.GroupId and Client.StartDate <= Claim.ServiceFrom and Client.RunoutDate>=claim.ServiceFrom )
GO
