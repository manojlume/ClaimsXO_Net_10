SET QUOTED_IDENTIFIER ON
GO

update Claim set Processed =null, ProcessedDate=null, PayTheProvider=null
where ID in(
			select ID from claim
			where CrossOverDate >= dateadd(m,-15, getdate())
			and ServiceFrom >= dateadd(m,-15, getdate())
			and TPAId='GDI'
			and Processed in ('INVPLAN','GDISDF','INVPART','NODEPC','NOTCOV', 'NONMATCH', 'NOPART', 'INVLH1CODE')
			and EIN in (select distinct EIN from Client where TPAId='GDI')
			)
GO

update claim set PayTheProvider ='1'  
where  Id in  
(  
	select distinct id from Claim  
	where TPAId='GDI'  
	and Processed is null  
	and ProviderAddress1 is not null  
	and ServiceType in ('H', 'D')
	and (ProviderName is not null or ProviderFirstName is not null or ProviderLastName is not null)   
	and exists ( 
				select 1 from Client 
				where (client.EIN=Claim.EIN or client.EIN=Claim.GroupId) 
				and (client.StartDate <= Claim.ServiceFrom and client.RunoutDate>=Claim.ServiceFrom) 
				and PayTheProvider='1' 
				) 
)
GO
