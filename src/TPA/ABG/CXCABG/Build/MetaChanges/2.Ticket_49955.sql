INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'ABG', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', CAST(0x00009D74011826C0 AS DateTime), 3, '', '0,1,2,3,4,5,6');



INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'PULL', 1, 'ftp\ABG\tocxc\xofilter', 'staging\ABG\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'ABG_EmployerPlan_*.csv', null, 'ABG', 'HPHC', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'TRUNCATE', 2, '', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'EMPLOYER_PLAN', null, 'ABG', 'HPHC', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'INSERT_EMPLOYER_PLAN', 3, 'staging\ABG\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', null, 'EmployerPlan_Schema.xml', 'ABG', 'HPHC', 'ABGEmployerPlanFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'ARCHIVE', 4, 'staging\ABG\in\xofilter', 'archive\ABG\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'ABG_EmployerPlan_*.csv', null, 'ABG', 'HPHC', null);
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'Y', 'Y');


insert into CXCMapMaster (MapId, TableName, MapType) Values('ABGEmployerPlanFilter','Client','ABGEmployerPlanFilter');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','Name','EmprName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','EmployerCode','TPAEmprId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','EIN','EmprId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','StartDate','PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','RunOutDate','PlanEndDate');
 