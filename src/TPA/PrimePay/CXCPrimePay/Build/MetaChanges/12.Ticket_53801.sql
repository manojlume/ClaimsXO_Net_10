INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('PrimePay_EmployerRuleIns', 'PrimePay_EmployerRuleIns', 'PrimePay', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES ('PrimePay_EmployerRuleIns', 'PrimePay_EmployerRuleIns', CAST(0x00009D74011826C0 AS DateTime), 3, '', '0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePay_EmployerRuleIns', 'PrimePay_EmployerRuleIns', 'PULL', 1, 'ftp\PrimePay\tocxc\xofilter', 'staging\PrimePay\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'PrimePay_EmployerRule_*.csv', null, 'PrimePay', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePay_EmployerRuleIns', 'PrimePay_EmployerRuleIns', 'TRUNCATE', 2, '', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'EMPLOYER_RULE', null, 'PrimePay', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePay_EmployerRuleIns', 'PrimePay_EmployerRuleIns', 'INSERT_EMPLOYER_RULE', 3, 'staging\PrimePay\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', null, 'PrimePay_EmployerRule_Schema.xml', 'PrimePay', null, 'PrimePayEmployerRuleFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePay_EmployerRuleIns', 'PrimePay_EmployerRuleIns', 'ARCHIVE', 4, 'staging\PrimePay\in\xofilter', 'archive\PrimePay\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'PrimePay_EmployerRule_*.csv', null, 'PrimePay', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('PrimePay_EmployerRuleIns', 'PrimePay_EmployerRuleIns', 'Y', 'Y');





insert into CXCMapMaster (MapId, TableName, MapType) Values('PrimePayEmployerRuleFilter','Eligibility','PrimePayEmployerRuleFilter');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayEmployerRuleFilter','CarrierId','CarrierId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayEmployerRuleFilter','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayEmployerRuleFilter','TPAEmployerId','EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayEmployerRuleFilter','RuleName','RuleName');

