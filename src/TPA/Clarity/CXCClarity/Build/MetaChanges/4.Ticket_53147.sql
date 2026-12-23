--Metadata for Clarity Eligibility insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('ClarityEligibilityFilter','Claim','ClarityEligibilityFilter');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','EIN','EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','MemberSSN','ParticipantSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','MemberId','ParticipantId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','SubscriberFirstName','ParticipantFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','SubscriberMiddleName','ParticipantMiddleInitial');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','SubscriberLastName','ParticipantLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','PlanStartDate','PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','PlanEndDate','PlanEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','UserDefined2','CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','UserDefined3','CoverageEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','UserDefined4','EffectiveDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','UserDefined5','TerminationDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','StatusIndicator','AccountStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','PlanId','PlanId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityEligibilityFilter','BenefitId','AccountTypeCode');


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Clarity_EligibilityFilterIns', N'Clarity_EligibilityFilterIns', N'Clarity', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Clarity_EligibilityFilterIns', N'Clarity_EligibilityFilterIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EligibilityFilterIns', N'Clarity_EligibilityFilterIns', N'PULL', 1, N'ftp\Clarity\tocxc\xofilter', N'staging\Clarity\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Clarity_CXC_Accounts_*.csv', null, 'Clarity', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EligibilityFilterIns', N'Clarity_EligibilityFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'Clarity', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EligibilityFilterIns', N'Clarity_EligibilityFilterIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\Clarity\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'Clarity_EligibilityFilter_schema.xml', 'Clarity', null, 'ClarityEligibilityFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_EligibilityFilterIns', N'Clarity_EligibilityFilterIns', N'ARCHIVE', 4, N'staging\Clarity\in\xofilter', N'archive\Clarity\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Clarity_CXC_Accounts_*.csv', null, 'Clarity', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Clarity_EligibilityFilterIns', N'Clarity_EligibilityFilterIns', N'Y', N'Y');