-- XO-9700: BCBSRI medical claim insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('HSAB_BCBSRIClaim', 'Claim', 'HSAB_BCBSRIClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'AdjustmentType', 'ClaimStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'AmtCharged', 'BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ClaimNumber', 'ExternalClaimID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ClaimRecordNum', 'ExternalClaimLine');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'CoIns', 'CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'Copay', 'CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'Deductible', 'DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'DependencyCode', 'DependentRelationship');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'GroupId', 'EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PatientFirstName', 'PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PatientLastName', 'PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PatientSSN', 'DependentSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PayorId', 'MemberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProcedureCode', 'ProcedureCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'Provider', 'PaymentProviderID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderAddress1', 'PaymentProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderAddress2', 'PaymentProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderCity', 'PaymentProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderId', 'PaymentProviderTaxID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderLastName', 'PaymentProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderName', 'ProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderState', 'PaymentProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderZip', 'PaymentProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ServiceFrom', 'ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ServiceTo', 'ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'SubscriberId', 'MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'TotalPatientLiability', 'MemberResponsibility');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined1', 'ClaimFor');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined2', 'OtherMemberResponsibilityAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined3', 'PaymentProviderAddress3');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined4', 'ProviderEIN');

insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI)
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'BCBSRI', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSRI', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_BCBSRI_562099_HSAB_Claims_*.txt', 'BCBSRI_Medical_schema.xml', 'HSAB', 'BCBSRI', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSRI_Medical_schema.xml', 'HSAB', 'BCBSRI', 'HSAB_BCBSRIClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_BCBSRI_562099_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSRI', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'Y', 'Y');


--monitor
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_BCBSRI_562099_HSAB_Claims_%.txt', null, 'HSAB', 'BCBSRI', null, null)