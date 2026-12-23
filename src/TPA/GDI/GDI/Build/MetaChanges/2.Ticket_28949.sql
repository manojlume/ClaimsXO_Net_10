-- MMS Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('MMSCLAIM','Claim','MMSClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ClaimRecordNum','ClaimLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','CoIns','CoIns');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','Copay','Copay');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','Deductible','Deductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','DependencyCode','PatientRelationshipCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','EIN','EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','EmployeeFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','EmployeeLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','PatientSSN','PatientSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','PayorId','EmployeeSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProcedureCode','ProcedureCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProviderAddress1','ProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProviderAddress2','ProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProviderCity','ProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProviderId','ProviderTaxId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProviderName','ProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProviderState','ProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ProviderZip','ProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ServiceFrom','ServiceFromDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ServiceTo','ServiceToDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','ServiceType','Channel');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MMSCLAIM','TypeOfService','CarrierID');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIMMS_ClaimIns', 'GDIMMS_ClaimIns', 'MMS', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIMMS_ClaimIns','GDIMMS_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIMMS_ClaimIns', 'GDIMMS_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\MMS', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'MMS_*.csv', null, 'GDI', 'MMS', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIMMS_ClaimIns', 'GDIMMS_ClaimIns', 'INSERT_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'MyMedicalShopper_schema.xml', 'GDI', 'MMS', 'MMSClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIMMS_ClaimIns', 'GDIMMS_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'MMS_*.csv', null, 'GDI', 'MMS', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIMMS_ClaimIns','GDIMMS_ClaimIns','Y','Y');


update lifecycle set CycleStateSeq=7 where CycleId='GDI_ClaimGen' and CycleState='GEN_LH1_CLAIM' and CycleStateSeq=6
update lifecycle set CycleStateSeq=8 where CycleId='GDI_ClaimGen' and CycleState='Push_Claim'  and CycleStateSeq=7
update lifecycle set CycleStateSeq=9 where CycleId='GDI_ClaimGen' and CycleState='CLAIMARCH'  and CycleStateSeq=8

update lifecycle set CycleStateSeq=7 where CycleId='GDI_RClaimGen' and CycleState='GEN_LH1_CLAIM_REPROCESS' and CycleStateSeq=6
update lifecycle set CycleStateSeq=8 where CycleId='GDI_RClaimGen' and CycleState='Push_Claim' and CycleStateSeq=7
update lifecycle set CycleStateSeq=9 where CycleId='GDI_RClaimGen' and CycleState='CLAIMARCH' and CycleStateSeq=8

update lifecycle set CycleStateSeq=7 where CycleId='GDI_ClaimReGen' and CycleState='GEN_LH1_CLAIM_REGEN' and CycleStateSeq=6
update lifecycle set CycleStateSeq=8 where CycleId='GDI_ClaimReGen' and CycleState='Push_Claim' and CycleStateSeq=7
update lifecycle set CycleStateSeq=9 where CycleId='GDI_ClaimReGen' and CycleState='CLAIMARCH'and CycleStateSeq=8


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 6, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'MMS', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 6, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'MMS', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 6, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'MMS', null, null, null);
