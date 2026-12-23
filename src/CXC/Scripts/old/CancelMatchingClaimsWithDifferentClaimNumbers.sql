SET QUOTED_IDENTIFIER ON
GO

update Claim set Processed='C', ProcessedDate=GETDATE() 
where Id in (
			 select a.Id
			 from Claim a,  
	             (select distinct TPAParticipantId, ServiceRecordNum, ServiceFrom, ProviderId, ProviderFirstName, ProviderLastname, xofilename,
	             Copay, Deductible,Coins, Servicetype from Claim  
                 where TPAId='GDI'  
                 and ReimbursementType='R'  
                 and Processed is null
                 ) b  
             where a.TPAId='GDI'
             and a.XOFileName=b.xofilename
             and a.ServiceType=b.ServiceType
             and a.TPAParticipantId=b.TPAParticipantId 
             and a.ServiceRecordNum!=b.ServiceRecordNum  
             and a.ReimbursementType='N'  
             and a.Processed is null
             and a.ClaimReceiptType = 'NOT DENIED' 
             and a.Owner is null
             
			 and (a.ServiceFrom=b.ServiceFrom)
             and  ( (a.ProviderId is null and b.ProviderId is null)
					or a.ProviderId=b.ProviderId )
             and  ( (a.ProviderFirstName is null and b.ProviderFirstName is null)
					or a.ProviderFirstName=b.ProviderFirstName )
			 and  ( (a.ProviderLastName is null and b.ProviderLastName is null)
					or a.ProviderLastName=b.ProviderLastName )
             and abs(isnull(a.Copay,0))=abs(isnull(b.Copay,0))  
             and abs(isnull(a.Coins,0))=abs(isnull(b.Coins,0))  
             and abs(isnull(a.Deductible,0))=abs(isnull(b.Deductible,0))  
            
             
             and not exists (select c1.id from Claim c1 where c1.ServiceRecordNum=b.ServiceRecordNum and c1.ReimbursementType in ('N', 'A') and (c1.Processed  is null or c1.Processed ='C') )  
			 and not exists (select c2.id from Claim c2 where c2.ServiceRecordNum=a.ServiceRecordNum and c2.ReimbursementType ='R' and (c2.Processed  is null or c2.Processed ='C') )

             union  

             select e.Id
			 from Claim d,  
	             (select distinct TPAParticipantId,ServiceRecordnum, ServiceFrom, ProviderId, ProviderFirstName,ProviderLastName,  xofilename,  
	             Copay, Deductible,Coins, ServiceType  , id
	             from Claim  
                 where TPAId='GDI'  
                 and ReimbursementType='R'  
                 and Processed is null 
             ) e  
             where d.TPAId='GDI' 
             and d.XOFileName=e.xofilename
             and d.ServiceType=e.ServiceType
             and d.TPAParticipantId=e.TPAParticipantId  
             and d.ServiceRecordNum!=e.ServiceRecordNum  
             and d.ReimbursementType='N' 
             and d.Processed is null
             and d.ClaimReceiptType = 'NOT DENIED' 
             and d.Owner is null 
             
			 and (d.ServiceFrom=e.ServiceFrom)
             and  ( (d.ProviderId is null and e.ProviderId is null)
					or d.ProviderId=e.ProviderId )
             and  ( (d.ProviderFirstName is null and e.ProviderFirstName is null)
					or d.ProviderFirstName=e.ProviderFirstName )
			 and  ( (d.ProviderLastName is null and e.ProviderLastName is null)
					or d.ProviderLastName=e.ProviderLastName )
             and abs(isnull(d.Copay,0))=abs(isnull(e.Copay,0))  
             and abs(isnull(d.Coins,0))=abs(isnull(e.Coins,0))  
             and abs(isnull(d.Deductible,0))=abs(isnull(e.Deductible,0))  
             
            
             and not exists (select f1.id from Claim f1 where f1.ServiceRecordNum=e.ServiceRecordNum and f1.ReimbursementType in ('N', 'A') and (f1.Processed  is null or f1.Processed ='C') )  
		     and not exists (select f2.id from Claim f2 where f2.ServiceRecordNum=d.ServiceRecordNum and f2.ReimbursementType='R'  and (f2.Processed  is null or f2.Processed ='C')  )

        
)

and  0 = (
			 select SUM( ISNULL(Copay,0) + isnull(deductible,0) + isnull(coins,0)) as total
			 from Claim a
             where a.TPAId='GDI' 
             and a.XOFileName=Claim.XOFileName
             and a.ServiceType=Claim.ServiceType
             and a.TPAParticipantId=Claim.TPAParticipantId
             and a.ReimbursementType in ('N', 'R')
             and a.Processed  is null 
             and a.ClaimReceiptType = 'NOT DENIED' 
             and a.Owner is null
             
			 and (a.ServiceFrom=Claim.ServiceFrom)
             and  ( (a.ProviderId is null and Claim.ProviderId is null)
				or a.ProviderId=Claim.ProviderId )
			 and  ( (a.ProviderFirstName is null and Claim.ProviderFirstName is null)
				or a.ProviderFirstName=Claim.ProviderFirstName )
			 and  ( (a.ProviderLastName is null and Claim.ProviderLastName is null)
				or a.ProviderLastName=Claim.ProviderLastName )
             and abs(isnull(a.Copay,0))=abs(isnull(Claim.Copay,0))
             and abs(isnull(a.Deductible,0))=abs(isnull(Claim.Deductible,0))
             and abs(isnull(a.CoIns,0)) =abs(isnull(Claim.coins,0))
    
)



