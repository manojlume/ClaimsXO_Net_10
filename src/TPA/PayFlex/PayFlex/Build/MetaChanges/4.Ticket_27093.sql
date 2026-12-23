

--PayFlex Channel Only Filter 

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_ChannelOnlyFilterProc', N'PayFlex_ChannelOnlyFilterProc', N'PayFlex', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'PayFlex_ChannelOnlyFilterProc', N'PayFlex_ChannelOnlyFilterProc', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_ChannelOnlyFilterProc', N'PayFlex_ChannelOnlyFilterProc', N'PULL', 1, N'ftp\PayFlex\tocxc\xofilter', N'staging\PayFlex\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_EMPLOYER_CHANNEL_ONLY_MATCH_*.PSV', null, 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_ChannelOnlyFilterProc', N'PayFlex_ChannelOnlyFilterProc', N'PROCESS_CHANNEL_ONLY_FILTER', 2, N'staging\PayFlex\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'PayFlex_ChannelOnlyFilter_schema.xml', 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_ChannelOnlyFilterProc', N'PayFlex_ChannelOnlyFilterProc', N'ARCHIVE', 3, N'staging\PayFlex\in\xofilter', N'archive\PayFlex\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_EMPLOYER_CHANNEL_ONLY_MATCH_*.PSV', null, 'PayFlex', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'PayFlex_ChannelOnlyFilterProc', N'PayFlex_ChannelOnlyFilterProc', N'Y', N'Y');


