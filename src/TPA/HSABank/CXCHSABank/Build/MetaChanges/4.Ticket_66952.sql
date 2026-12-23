--Claims Processing (Validations)
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_ClaimProc', 'HSABank_ClaimProc', 'UPDATE_POSTVALIDATE_CLAIM', 2, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HSAB', null, null);



-- Wex Claims Import Gen
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_WexImport_ClaimGen','HSABank_WexImport_ClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'GEN_LH1_CLAIM', 1, null, 'staging\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'HSAB', null, null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'Push_Claim', 2, 'staging\HSAB\out\claims', 'ftp\HSAB\fromcxc\WEX', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null,'HSAB', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'CLAIMARCH', 3, 'staging\HSAB\out\claims', 'archive\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null, 'HSAB', null, null, null);




Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_WexImport_ClaimGen','HSABank_WexImport_ClaimGen','Y','Y');