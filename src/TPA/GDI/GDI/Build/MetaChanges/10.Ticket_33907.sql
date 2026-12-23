

--Generate EmployeeMatch Report


INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'GDIEmployeeNameMatch', N'Claim', N'GDIEmployeeNameMatch');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'CarrierId','Carrier in Claim');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'EIN','ExternalId in Claim');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'payorid','SSN in Claim');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'EmployeeFirstName','First Name in Claim');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'EmployeeLastName','Last Name in Claim');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'SubscriberSSN','SSN in Elig');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'SubscriberFirstName','First Name in Elig');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'SubscriberLastName','Last Name in Elig');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIEmployeeNameMatch', 'EmployerName','Employer Name in Elig');
 
  

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDI_ManualEmployeeWithNameMatchGen', 'GDI_ManualEmployeeWithNameMatchGen', 'GDI', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDI_ManualEmployeeWithNameMatchGen','GDI_ManualEmployeeWithNameMatchGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDI_ManualEmployeeWithNameMatchGen', 'GDI_ManualEmployeeWithNameMatchGen', 'UPDATE_MISSING_SSN_FOR_INVPART', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDI_ManualEmployeeWithNameMatchGen', 'GDI_ManualEmployeeWithNameMatchGen', 'GEN_MANUALEMPLOYEE_WITH_NAME_MATCH', 2, null, 'staging\GDI\out\reports', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'GDI_EmployeeMatch_Report_schema.xml', 'GDI', null, 'GDIEmployeeNameMatch', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_ManualEmployeeWithNameMatchGen', 'GDI_ManualEmployeeWithNameMatchGen', 'PUSH', 3, 'staging\GDI\out\reports', 'ftp\GDI\fromcxc\reports', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'EmployeeNameMatch_*.csv', null,'GDI', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_ManualEmployeeWithNameMatchGen', 'GDI_ManualEmployeeWithNameMatchGen', 'ARCHIVE', 4, 'staging\GDI\out\reports', 'archive\GDI\out\reports', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'EmployeeNameMatch_*.csv', null, 'GDI', null, null);



Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDI_ManualEmployeeWithNameMatchGen','GDI_ManualEmployeeWithNameMatchGen','Y','Y');



