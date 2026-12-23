-- DeltaDentalMA
insert into CXCMapMaster (MapId, TableName, MapType) values ('DeltaDentalMAClaim', 'Claim', 'DeltaDentalMAClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'AdjustmentType', 'AdjustmentCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'AmtCharged', 'BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'AmtPaid', 'PaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ClaimNumber', 'ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ClaimRecordNum', 'LineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'Coins', 'CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'Copay', 'CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'DependencyCode', 'RelationshipCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PatientFirstName', 'MemberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PatientDOB', 'MemberDOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PatientLastName', 'MemberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PayorId', 'MemberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PlanId', 'PlanID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProcedureCode', 'ProcedureCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderAddress1', 'BusinessAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderAddress2', 'BusinessAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderCity', 'BusinessCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderId', 'BillingNPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderName', 'BusinessName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderState', 'BusinessState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderZip', 'BusinessZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ReimbursementDate', 'PayDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'RenderingProviderFirstName', 'ProviderFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'RenderingProviderLastName', 'ProviderLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ServiceFrom', 'ServiceDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'SubscriberId', 'MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'TotalPatientLiability', 'PatientPaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'UserDefined1', 'ProviderNPI'); 


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'DeltaDentalMA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_DeltaDentalMA_ClaimIns','HSABank_DeltaDentalMA_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalMA', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMA_904533_HSAB_Claims_*.txt', 'DeltaDentalMA_schema.xml', 'HSAB', 'DeltaDentalMA', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'DeltaDentalMA_schema.xml', 'HSAB', 'DeltaDentalMA', 'DeltaDentalMAClaim', 'D');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMA_904533_HSAB_Claims_*.txt', NULL, 'HSAB', 'DeltaDentalMA', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_DeltaDentalMA_ClaimIns','HSABank_DeltaDentalMA_ClaimIns','Y','Y');

