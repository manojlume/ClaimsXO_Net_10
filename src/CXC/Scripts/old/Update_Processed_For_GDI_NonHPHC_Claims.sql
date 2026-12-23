SET QUOTED_IDENTIFIER ON
GO

update Claim set Processed =null, ProcessedDate=null
where ID in(
select ID from claim
where CrossOverDate >='20140101'
and ServiceFrom >='20140101'
and TPAId='GDI'
and CarrierId!='HPHC'
and Processed in ('INVPLAN','GDISDF','INVPART','NODEPC','NOTCOV')
and EIN in (select distinct EIN from Client where TPAId='GDI' and CarrierId!='HPHC') )
GO

UPDATE claim set PayTheProvider ='1'  
where  Id in  
(  
select distinct id from Claim  
where TPAId='GDI'  
and CarrierId!='HPHC'
and TargetSystem is null  
and Processed is null  
and ProviderAddress1 is not null  
and (ProviderName is not null or ProviderFirstName is not null or ProviderLastName is not null)  
and exists (  
select * from Client  
where (client.EIN=claim.EIN or client.EIN=Claim.GroupId)  
and PayTheProvider='1' )
)  
GO
