--MetaData for Metric update

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', N'CXC', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'HSAB', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', N'Y', N'Y');





-- Audit Report
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', N'CXCAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HSAB', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', N'Y', N'Y')