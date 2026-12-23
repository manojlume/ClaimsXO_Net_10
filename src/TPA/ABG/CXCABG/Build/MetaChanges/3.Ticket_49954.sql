

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'ABG', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABG_ClaimGen','ABG_ClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'GEN_ALGCLAIM', 1, NULL, 'staging\ABG\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'ABG_ALGClaimsImport_schema.xml', 'ABG', NULL, 'ALGClaimsImport');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'PUSH', 2, 'staging\ABG\out\claims', 'ftp\ABG\fromcxc\alegeus', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'ABG_ALG_Claims_*.mbi',NULL, 'ABG', NULL, NULL);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'ARCHIVE', 3, 'staging\ABG\out\claims', 'archive\ABG\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'ABG_ALG_Claims_*.mbi',NULL, 'ABG', NULL, NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABG_ClaimGen','ABG_ClaimGen','Y','Y');


