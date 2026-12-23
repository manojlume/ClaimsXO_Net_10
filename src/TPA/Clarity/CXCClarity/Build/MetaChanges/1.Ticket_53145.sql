-- Insert Employer filter

insert into CXCMapMaster (MapId, TableName, MapType) Values('ClarityEmployer','Employer','ClarityEmployer');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','Account','PlanType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','EIN','EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','EndDate','PlanEnd');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','GracePeriodEndDate','GracePeriod');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','Name','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','PlanId','PlanId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','RunOutDate','RunOut');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEmployer','StartDate','PlanStart');


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Clarity_EmployerIns', N'Clarity_EmployerIns', N'Clarity', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Clarity_EmployerIns', N'Clarity_EmployerIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EmployerIns', N'Clarity_EmployerIns', N'PULL', 1, N'ftp\Clarity\tocxc\xofilter', N'staging\Clarity\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'BENEFL_EMPR_PLANS_*.csv', null, 'Clarity', 'Clarity', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EmployerIns', N'Clarity_EmployerIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'CLIENT_FILTER', null, 'Clarity', 'Clarity', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EmployerIns', N'Clarity_EmployerIns', N'INSERT_EMPLOYER', 3, N'staging\Clarity\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'Clarity_EmployerFilter_schema.xml', 'Clarity', 'Clarity', 'ClarityEmployer');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EmployerIns', N'Clarity_EmployerIns', N'ARCHIVE', 4, N'staging\Clarity\in\xofilter', N'archive\Clarity\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'BENEFL_EMPR_PLANS_*.csv', null, 'Clarity', 'Clarity', null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Clarity_EmployerIns', N'Clarity_EmployerIns', N'Y', N'Y');

