-- Prepare to Reprocess claims
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_Prepare_ClaimReProc', 'Elevate_Prepare_ClaimReProc', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_Prepare_ClaimReProc','Elevate_Prepare_ClaimReProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_Prepare_ClaimReProc', 'Elevate_Prepare_ClaimReProc', 'PREPARE_TO_REPROCESS_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Elevate', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_Prepare_ClaimReProc','Elevate_Prepare_ClaimReProc','Y','Y');


-- Elevate Claim Gen for Reprocess

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_RClaimGen','Elevate_RClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'GEN_CLAIM_REPROCESS', 1, null, 'staging\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'ElevateClaimGen_schema.xml', 'Elevate', NULL, 'ElevateClaimGen');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'Push_Claim', 2, 'staging\Elevate\out\claims', 'ftp\Elevate\fromcxc\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_*.ext', NULL,'Elevate', NULL, NULL);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'CLAIMARCH', 3, 'staging\Elevate\out\claims', 'archive\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_*.ext', NULL, 'Elevate', NULL, NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_RClaimGen','Elevate_RClaimGen','Y','Y');


-- Elevate Manual Claim Gen for Reprocess

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_RManualClaimGen','Elevate_RManualClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])   
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'GEN_MANUALCLAIM_REPROCESS', 1, NULL, 'staging\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'ElevateManualClaim_schema.xml', 'Elevate', null, 'ElevateManualClaimGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'Push_Claim', 2, 'staging\Elevate\out\claims', 'ftp\Elevate\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_MANUAL_*.csv', null,'Elevate', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'CLAIMARCH', 3, 'staging\Elevate\out\claims', 'archive\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_MANUAL_*.csv', null, 'Elevate', null, null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_RManualClaimGen','Elevate_RManualClaimGen','Y','Y');



-- Elevate Audit For Reprocess
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', N'CXCAUDIT_REPROCESS', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'Elevate', null, null, null);


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', N'Y', N'Y')