--Elevate Eligibility Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('ElevateEligibility','Eligibility','ElevateEligibility');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','EmployerCode','EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','SubscriberFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','SubscriberLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','SubscriberSSN','EmployeeSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','CoverageType','CoverageType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','MemberFirstName','DependantFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','MemberLastName' ,'DependantLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','MemberSSN','DependantSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','BenefitEffectiveDate','CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','BenefitTermDate','CoverageEndDate');


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'Elevate', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'PULL', 1, N'ftp\Elevate\tocxc\xofilter', N'staging\Elevate\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Eligibility_*.csv', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\Elevate\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'Elevate_Eligibility_schema.xml', 'Elevate', null, 'ElevateEligibility');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'ARCHIVE', 4, N'staging\Elevate\in\xofilter', N'archive\Elevate\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Eligibility_*.csv', null, 'Elevate', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'Y', N'Y');


