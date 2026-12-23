
-- BCBSSC Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('BCBSSCClaim', 'Claim', 'BCBSSCClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'AdjustmentType', 'CLM-ADJ-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'AmtAllowed', 'HRA-ELIG-AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'AmtPaid', 'HRA-PAID-AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ClaimNumber', 'CLAIM NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ClaimRecordNum', 'LINE-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'CoIns', 'COINS-RATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'DependencyCode', 'RELATIONSHIP');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'EmployeeFirstName', 'SUBS-FNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'EmployeeLastName', 'SUBS-LNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'GroupId', 'CLI_NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'InNetwork', 'BENE_TYP');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PatientFirstName', 'PAT-FIRST-NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PatientId', 'PAT-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PatientLastName', 'PAT-LNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PayorId', 'SUBSCR-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderAddress1', 'PRV-ADDRESS2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderCity', 'PRV-CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderId', 'BILLING - NPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderName', 'PRV-ALPHA-NME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderNum', 'RENDERING - NPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderState', 'PRV-STATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderZip', 'PRV-ZIP-CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ReimbursementDate', 'DTE-DISP');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceFrom', 'DTE-SRVC-BEG');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceTo', 'DTE-SRVC-END');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceType', 'COVR-INDC');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceTypeCode', 'RPT-TYP-OF-SRVC');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'TPAParticipantId', 'SCRAMBLED ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined1', 'ITS-CLAIM-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined2', 'PAY-TO-CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined3', 'SUB-CLM-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined4', 'AMT-DEDN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined5', 'SPECL-DED');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined8', 'ALTID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined9', 'AMMS-STAT-CD');


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'BCBSSC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_BCBSSC_ClaimIns','HSABank_BCBSSC_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSSC', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_NationalAlliance_904533_HSAB_Claims_*.txt', 'BCBSSC_Medical_schema.xml', 'HSAB', 'BCBSSC', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSSC_Medical_schema.xml', 'HSAB', 'BCBSSC', 'BCBSSCClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_NationalAlliance_904533_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSSC', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_BCBSSC_ClaimIns','HSABank_BCBSSC_ClaimIns','Y','Y');

