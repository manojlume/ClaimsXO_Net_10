-- BCBSMN Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('BCBSMNClaim', 'Claim', 'BCBSMNClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AdjustmentType', 'ProcessStatusCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AmtAllowed', 'AllowedAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AmtCharged', 'TotalSubmittedCharges');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AmtPaid', 'Payment');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ClaimNumber', 'ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ClaimRecordNum', 'LineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'Coins', 'CoInsuranceCoPay');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'Deductible', 'DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'EmployeeFirstName', 'ContractHolderFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'EmployeeLastName', 'ContractHolderLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'GroupId', 'GroupNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PatientFirstName', 'PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PatientDOB', 'PatientBirthDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PatientLastName', 'PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PayorId', 'EmployeeAgreementNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderAddress1', 'BillingProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderAddress2', 'BillingProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderCity', 'BillingProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderName', 'BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderState', 'BillingProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderZip', 'BillingProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'RenderingProviderLastName', 'NameOfPerformingProvider');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ServiceFrom', 'FromDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ServiceTo', 'ThroughDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined1', 'ClientNumber'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined2', 'COBAmount'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined6', 'AdjustmentDate'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined7', 'FinalizationDate'); 


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'BCBSMN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_BCBSMN_ClaimIns','HSABank_BCBSMN_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSMN', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSMN_437847_HSAB_Claims_*.txt', 'BCBSMN_Medical_schema.xml', 'HSAB', 'BCBSMN', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSMN_Medical_schema.xml', 'HSAB', 'BCBSMN', 'BCBSMNClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSMN_437847_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSMN', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_BCBSMN_ClaimIns','HSABank_BCBSMN_ClaimIns','Y','Y');

