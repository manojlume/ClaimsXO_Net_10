SET QUOTED_IDENTIFIER ON
GO
update 
Claim set TPAParticipantId=(select TPAParticipantid from Participant 
where Participant.ParticipantId=Claim.PayorId and Participant.Channel=claim.ServiceType and Participant.Account='FSA-MED') 
where exists (select 1 from Participant where Participant.ParticipantId=Claim.PayorId and Participant.Account='FSA-MED') 
and len(TPAParticipantId) < 12 and Processed is null 
GO
update 
Claim set TPAParticipantId=(select TPAParticipantid from Participant 
where Participant.ParticipantId=Claim.PayorId and Participant.Channel=claim.ServiceType and Participant.Account='HRA') 
where exists (select 1 from Participant where Participant.ParticipantId=Claim.PayorId and Participant.Account='HRA') 
and len(TPAParticipantId) < 12 and Processed is null 
GO
