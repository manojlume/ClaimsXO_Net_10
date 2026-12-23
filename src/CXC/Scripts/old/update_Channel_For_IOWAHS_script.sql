SET QUOTED_IDENTIFIER ON
GO
delete from Participant where Channel = 'C' and CarrierId = 'IOWAHS' and SenderId = 'TASC';
GO
insert into Participant (ParticipantId, EIN, LegacyId, TPAParticipantId,StartDate,EndDate,Account,Channel,AutoReimbursementInd,SenderId,UserDefined1,UserDefined2,GracePeriodEndDate,RunOutDate,CarrierId,FirstName,LastName,MiddleName,LastUpdatedDate,EmployerName,GroupId,TPACode) (select ParticipantId, EIN, LegacyId, TPAParticipantId,StartDate,EndDate,Account,'C',AutoReimbursementInd,SenderId,UserDefined1,UserDefined2,GracePeriodEndDate,RunOutDate,CarrierId,FirstName,LastName,MiddleName,LastUpdatedDate,EmployerName,GroupId,TPACode from Participant where CarrierId='IOWAHS' and Channel = 'P');
GO
