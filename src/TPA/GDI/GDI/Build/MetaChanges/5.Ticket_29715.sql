update lifecycle set cycleStateSeq=5
where CycleState='ARCHIVE'and cycleid='GDI_ClientIns'

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'GDI_ClientIns', N'GDI_ClientIns', N'VALIDATE_CLIENT', 4, N'', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'GDI', null, null);
