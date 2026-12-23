SET QUOTED_IDENTIFIER ON
GO

select 'Updating EIN for ABCBS DependantCare claims'
update Claim 
set Processed='INVPART', EIN=b.EIN 
from Claim, (select Id,p.EIN from Claim c, Participant p 
where C.Processed='NOEIN' and C.CarrierId='ABCBS' and P.SenderId='TASC' and c.CrossOverDate > (getdate()-365) and c.ServiceType=p.Channel and c.TPAParticipantId=P.TPAParticipantId) as b  
where Claim.Id=b.Id and ServiceType = 'C'
GO



select 'Resetting Processed and ProcessedDate for DependantCare claims'
update Claim set Processed =null, ProcessedDate=null
where ID in(
select ID from claim
where CrossOverDate > (getdate()-365)
and TPAId='TASC'
and ServiceType = 'C' 
and Processed in ('INVPART','INVTPAP', 'SDF')
and Payorid in (select distinct Participantid from Participant 
				where SenderId = 'TASC') )
GO


select 'update TPAParticipantId for DependantCare claims'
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
and ServiceType = 'C'
GO
