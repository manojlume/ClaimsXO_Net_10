SET QUOTED_IDENTIFIER ON
GO

select 'Updating EIN for ABCBS claims'
update Claim 
set Processed='INVPART', EIN=b.EIN 
from Claim, (select Id,p.EIN from Claim c, Participant p 
where C.Processed='NOEIN' and C.CarrierId='ABCBS' and P.SenderId='TASC' and c.CrossOverDate > (getdate()-365) and c.ServiceType=p.Channel and c.TPAParticipantId=P.TPAParticipantId) as b  
where Claim.Id=b.Id and ServiceType <> 'C'
GO

select 'Updating PayorId for Coventry and UHCRV claims'
update Claim set PayorId=  
                         (select distinct MemberSSN from MemberMap b  
                         where b.TPAId=Claim.TPAId  
                          and (  CarrierId='Coventry' 
								 or (CarrierId='UHCRV' and ServiceType='P')
							  )	
                         and b.MemberId=Claim.SubscriberId) 
             where Processed='INVPART'
			 and CrossOverDate > (getdate()-365)
             and TPAId='TASC' 
             and (  CarrierId='Coventry' 
					or (CarrierId='UHCRV' and ServiceType='P')
				 )	
             and exists (select MemberSSN from MemberMap b  
                         where b.TPAId=Claim.TPAId  
                         and b.MemberId=Claim.SubscriberId
						 and b.CarrierId=Claim.CarrierId
                         and exists ( select TPAParticipantId from Participant c where c.CarrierId=b.CarrierId and c.ParticipantId= b.MemberSSN )
                         ) 
GO    


select 'Updating EIN for BCBSMA claims'
update Claim  set Processed =null, ProcessedDate=null, EIN = (select distinct ein from Participant b where b.ParticipantId=Claim.payorid and b.CarrierId='BCBSMA')
where CarrierId='BCBSMA'
and processed in ('INVPART', 'NOEIN')
and CrossOverDate > (getdate()-365)
and exists (select * from Participant b where b.ParticipantId=Claim.payorid and b.CarrierId='BCBSMA')	
GO


select 'Updating EIN from GroupMap'
update Claim set GroupId=EIN, EIN =   
			   (select EIN from GroupMap b   
			   where b.TPAId=Claim.TPAId 
			   and b.CarrierId = Claim.CarrierId  
			   and b.GroupId=Claim.EIN)  
where TPAId='TASC' 
and CrossOverDate > (getdate()-365)
and CarrierId in (select distinct CarrierId from GroupMap b where b.TPAId=Claim.TPAId  and b.CarrierId = Claim.CarrierId)
and Processed = 'INVPART'
and ein in (select GroupId from GroupMap b    
           where b.TPAId=Claim.TPAId 
           and b.CarrierId = Claim.CarrierId  
           and b.GroupId=Claim.EIN )  
GO


select 'Updating CarrierID for claims from BCBSIL feed'
update Claim set CarrierId=   
                         (select distinct CarrierId from Participant b   
                         where b.SenderId=Claim.TPAId  
                         and b.CarrierId in ('BCBSTX', 'BCBSOK')   
                         and b.EIN=Claim.EIN)  
where TPAId='TASC' 
and CrossOverDate > (getdate()-365)
and CarrierId ='BCBSIL'
and Processed ='INVPART'
and CarrierId != (select distinct CarrierId from Participant b   
                 where b.SenderId=Claim.TPAId
                 and b.CarrierId in ('BCBSTX', 'BCBSOK')   
                 and b.EIN=Claim.EIN)  
GO				 
				 
				 
select 'Updating CarrierID for claims from MMOH feed'
update Claim set CarrierId=   
                         (select distinct CarrierId from Participant b   
                         where b.SenderId=Claim.TPAId  
                         and b.CarrierId ='MedMutOH'
                         and b.EIN=Claim.EIN)  
where TPAId='TASC' 
and CrossOverDate > (getdate()-365)
and CarrierId ='CarolinaCare'
and Processed ='INVPART'
and CarrierId != (select distinct CarrierId from Participant b   
                 where b.SenderId=Claim.TPAId
                 and b.CarrierId ='MedMutOH'
                 and b.EIN=Claim.EIN) 
GO				 



select 'Resetting Processed and ProcessedDate MMOH claim'
update Claim set Processed =null, ProcessedDate=null
where ID in(
select ID from claim
where CrossOverDate > (getdate()-365)
and TPAId='TASC'
and CarrierId in ('CarolinaCare'  , 'MedMutOH')
and ServiceType='H'  
and Processed in ('INVPART','INVTPAP', 'SDF')
and Payorid in (select distinct ParticipantPartialId from Participant 
				where SenderId = 'TASC'
				and CarrierId in ('CarolinaCare'  , 'MedMutOH')
				and ServiceType='H' )) 
GO

select 'Resetting Processed and ProcessedDate'
update Claim set Processed =null, ProcessedDate=null
where ID in(
select ID from claim
where CrossOverDate > (getdate()-365)
and TPAId='TASC'
and ServiceType <> 'C' 
and Processed in ('INVPART','INVTPAP', 'SDF')
and Payorid in (select distinct Participantid from Participant 
				where SenderId = 'TASC') )
GO




-- update TPAParticipantId for CarolinaCare Medical claims by looking up ParticipantPartialId
select 'Update TPAParticipantId for MMOH claims'
update Claim set TPAParticipantId =  
(  
	select distinct b.TPAParticipantId  
	from Participant b   
	where b.ParticipantPartialId = Claim.PayorId  
	and b.FirstName = Claim.EmployeeFirstName  
	and b.LastName = Claim.EmployeeLastName  
	and b.EIN= Claim.EIN  
	and b.Channel= Claim.ServiceType  
	and b.CarrierId=Claim.CarrierId  
	and b.SenderId=Claim.TPAId  
)  
where Processed is null  
and TPAParticipantId is null  
and TPAId='TASC'  
and CarrierId in ('CarolinaCare'  , 'MedMutOH')
and ServiceType='H'  
GO


-- update TPAParticipantId for all non-DependantCare TASC claims by looking up ParticipantId
select 'Updating TPAParticipantId '
update Claim set TPAParticipantId = 
(
	select distinct b.TPAParticipantId 
	from Participant b 
	where b.ParticipantId=Claim.PayorId
	and b.EIN= Claim.EIN
	and b.Channel= Claim.ServiceType
	and b.CarrierId=Claim.CarrierId
)
where Processed is null
and TPAParticipantId is null
and TPAId='TASC'
and ServiceType <> 'C'
GO







--update Patient Last Name in all TASC claims if it is null
select 'Updating PatientLastName '
update Claim set PatientLastName =  
(  
	select distinct b.LastName  
	from Participant b   
	where  b.SenderId=Claim.TPAId  
	and b.CarrierId=Claim.CarrierId 
	and b.EIN= Claim.EIN 
	and b.Channel= Claim.ServiceType  
	and b.TPAParticipantId=Claim.TPAParticipantId  
)  
where TPAId='TASC' 
and Processed is null  
and TPAParticipantId is not null  
and PatientFirstName is not null  
and isnull(PatientLastName,'')=''  
