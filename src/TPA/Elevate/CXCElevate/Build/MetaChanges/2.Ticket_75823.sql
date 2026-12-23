--Elevate Client Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('ElevateClient','Client','ElevateClient');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','EmployerCode','EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','Name','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','CarrierId','CarrierId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','StartDate','PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','EndDate','PlanEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','RunOutDate','RunOutEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','MedDeductible','MedicalDeductibleIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','MedCopay','MedicalCopayIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','MedCoins','MedicalCoInsuranceIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PharmaDeductible','RxDeductibleIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PharmaCopay','RxCopayIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PharmaCoins','RxCoInsuranceIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','Dental','DentalIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PayTheProvider','MedicalPayTheProvider');



INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'Elevate', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'PULL', 1, N'ftp\Elevate\tocxc\xofilter', N'staging\Elevate\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Control*.csv', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'CLIENT_FILTER', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'INSERT_CLIENT', 3, N'staging\Elevate\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'Elevate_Control_schema.xml', 'Elevate', null, 'ElevateClient');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'VALIDATE_CLIENT', 4, N'', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'ARCHIVE', 5, N'staging\Elevate\in\xofilter', N'archive\Elevate\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Control*.csv', null, 'Elevate', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'Y', N'Y');
