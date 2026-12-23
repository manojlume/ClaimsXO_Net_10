SET QUOTED_IDENTIFIER ON
GO

update Claim set Processed =null, ProcessedDate=null
where ID in(
select ID from claim
where CrossOverDate >='20150101'
and ServiceFrom >='20150101'
and TPAId='GDI'
and Processed in ('INVPLAN','GDISDF','INVPART','NODEPC','NOTCOV', 'NONMATCH')
and EIN in (select distinct EIN from Client where TPAId='GDI'))
GO

UPDATE claim set PayTheProvider ='1'  
where  Id in  
(  
select distinct id from Claim  
where TPAId='GDI'  
and Processed is null  
and ProviderAddress1 is not null  
and (ProviderName is not null or ProviderFirstName is not null or ProviderLastName is not null)  
and exists (  
select * from Client  
where (client.EIN=claim.EIN or client.EIN=Claim.GroupId)  
and PayTheProvider='1' )
)  
GO
