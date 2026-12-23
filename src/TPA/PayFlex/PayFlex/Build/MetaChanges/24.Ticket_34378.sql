SET QUOTED_IDENTIFIER ON
GO

insert into CXCMapMaster (MapId, TableName, MapType) Values('PayFlexEmployerRule','EmployerRule','PayFlexEmployerRule');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEmployerRule','TPAEmployerId','EIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEmployerRule','EmployerName','EmployerName');
 

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_ChannelSpecificFilterIns', N'PayFlex_ChannelSpecificFilterIns', N'PayFlex', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'PayFlex_ChannelSpecificFilterIns', N'PayFlex_ChannelSpecificFilterIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_ChannelSpecificFilterIns', N'PayFlex_ChannelSpecificFilterIns', N'PULL', 1, N'ftp\PayFlex\tocxc\xofilter', N'staging\PayFlex\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_EMPLOYER_CHANNEL_ONLY_MATCH_*.psv', null, 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_ChannelSpecificFilterIns', N'PayFlex_ChannelSpecificFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'CHANNEL_SPECIFIC_FILTER', null, 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_ChannelSpecificFilterIns', N'PayFlex_ChannelSpecificFilterIns', N'INSERT_CHANNEL_SPECIFIC_FILTER', 3, N'staging\PayFlex\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'PayFlex_ChannelOnlyFilter_schema.xml', 'PayFlex', null, 'PayFlexEmployerRule');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_ChannelSpecificFilterIns', N'PayFlex_ChannelSpecificFilterIns', N'ARCHIVE', 4, N'staging\PayFlex\in\xofilter', N'archive\PayFlex\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_EMPLOYER_CHANNEL_ONLY_MATCH_*.psv', null, 'PayFlex', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'PayFlex_ChannelSpecificFilterIns', N'PayFlex_ChannelSpecificFilterIns', N'Y', N'Y');

