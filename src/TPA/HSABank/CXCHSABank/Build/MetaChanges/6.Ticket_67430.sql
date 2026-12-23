
-- Prepare to Reprocess claims
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Prepare_ClaimReProc', 'HSABank_Prepare_ClaimReProc', 'PrimePay', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Prepare_ClaimReProc','HSABank_Prepare_ClaimReProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Prepare_ClaimReProc', 'HSABank_Prepare_ClaimReProc', 'PREPARE_TO_REPROCESS_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HSAB', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Prepare_ClaimReProc','HSABank_Prepare_ClaimReProc','Y','Y');



-- Wex Claims Import Gen for Reprocess
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_WexImport_RClaimGen','HSABank_WexImport_RClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 1, null, 'staging\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'HSAB', null, null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'Push_Claim', 2, 'staging\HSAB\out\claims', 'ftp\HSAB\fromcxc\WEX', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null,'HSAB', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'CLAIMARCH', 3, 'staging\HSAB\out\claims', 'archive\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null, 'HSAB', null, null, null);



Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_WexImport_RClaimGen','HSABank_WexImport_RClaimGen','Y','Y');





-- Audit Report for Reprocess
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', N'CXCAUDIT_REPROCESS', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HSAB', null, null, null);


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', N'Y', N'Y')