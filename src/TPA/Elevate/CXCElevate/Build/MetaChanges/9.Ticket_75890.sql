-- Elevate Audit
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', N'CXCAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'Elevate', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', N'Y', N'Y')