SET QUOTED_IDENTIFIER ON
GO
update Claim  set EIN = (select distinct ein from Participant b where b.ParticipantId=Claim.payorid and b.CarrierId='BCBSMA')
where CarrierId='BCBSMA'
and processed is null
and exists (select * from Participant b where b.ParticipantId=Claim.payorid and b.CarrierId='BCBSMA')
GO