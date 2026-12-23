-- Regence Claim Insert


insert into CXCMapMaster (MapId, TableName, MapType) values ('HSAB_RegenceClaim', 'Claim', 'HSAB_RegenceClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'AdjustmentType', 'ClaimStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ClaimNumber', 'ClaimID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ClaimRecordNum', 'ClaimLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'EmployeeFirstName', 'SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'EmployeeLastName', 'SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'EmployerName', 'GroupName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'GroupId', 'GroupID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientFirstName', 'MemberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientId', 'MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientLastName', 'MemberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientSSN', 'MemberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PayorId', 'SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderAddress1', 'BillingProviderAddressLine1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderAddress2', 'BillingProviderAddressLine2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderCity', 'BillingProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderId', 'BillingProviderNPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderName', 'BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderState', 'BillingProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderZip', 'BillingProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ReimbursementDate', 'ClaimPaidDt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'RenderingProviderLastName', 'ServicingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ServiceFrom', 'ServiceBeginDt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ServiceTo', 'ServiceEndDt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'SubscriberId', 'SubscriberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'TotalPatientLiability', 'TotalClmPatRespAmt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'UserDefined1', 'PatientProviderAccountNo');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'UserDefined2', 'ServicingProviderNPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'UserDefined3', 'ParentGroupID');


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'Regence', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Regence', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_CAMBIA_940655_HSAB_Claims_*.txt', 'Regence_Medical_Schema.xml', 'HSAB', 'Regence', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'Regence_Medical_schema.xml', 'HSAB', 'Regence', 'HSAB_RegenceClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_CAMBIA_940655_HSAB_Claims_*.txt', NULL, 'HSAB', 'Regence', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'Y', 'Y');
