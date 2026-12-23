SET QUOTED_IDENTIFIER ON
GO
 
update Claim set Processed =null, ProcessedDate=null
where ID in(
			select ID from claim
			where TPAId='GDI'
			and CarrierId!='HPHC'
			and Processed in ('INVPLAN', 'GDISDF')
			and exists ( select id from Client where Client.TPAId='GDI' and Client.CarrierId=Claim.CarrierId  and Client.EIN=Claim.EIN )
			)
GO
 
