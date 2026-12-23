--HSABank OptIn/Eligibility Filter Insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HSABankEligibilityFilter','Eligibility','HSABankEligibilityFilter');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','TargetSystem','AdminAlias');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','EIN','EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','SubscriberFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','SubscriberLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','SubscriberSSN','EmployeeSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','PlanPeriod','PlanYearName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','PlanName','PlanName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','BenefitEffectiveDate' ,'CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','RunOutDate','RunoutEndDate');
 


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'HSAB', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'PULL', 1, N'ftp\HSAB\tocxc\xofilter', N'staging\HSAB\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HSAB_999998_STDELIG_*.csv', null, 'HSAB', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'HSAB', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\HSAB\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'EligibilityFilter_schema.xml', 'HSAB', null, 'HSABankEligibilityFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'ARCHIVE', 4, N'staging\HSAB\in\xofilter', N'archive\HSAB\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HSAB_999998_STDELIG_*.csv', null, 'HSAB', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'Y', N'Y');