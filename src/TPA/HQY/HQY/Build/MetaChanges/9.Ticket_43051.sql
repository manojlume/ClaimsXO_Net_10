--HQY Check Duplicate Claims

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_CheckDuplicateClaim', 'HQY_CheckDuplicateClaim', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HQY_CheckDuplicateClaim','HQY_CheckDuplicateClaim',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');
 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HQY_CheckDuplicateClaim', 'HQY_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQY', 'HQY', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_CheckDuplicateClaim','HQY_CheckDuplicateClaim','Y','Y');

