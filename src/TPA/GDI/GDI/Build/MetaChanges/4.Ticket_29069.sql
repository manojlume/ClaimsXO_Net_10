--Tufts Pharma Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('TuftsPharmaClaim','Claim','TuftsPharmaClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','AdjustmentType','RECORD_STATUS_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','AdjClaimNumber','DOCUMENT_SEQUENCE_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','AmtPaid','PAID_AMOUNT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','ClaimNumber','DOCUMENT_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','Copay','STANDARD_COPAY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','Deductible','FRONT_END_DEDUCTIBLE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','EIN','HOME_GROUP_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','EmployeeFirstName','SUBSCRIBER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','EmployeeLastName','SUBSCRIBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','EmployerName','HOME_GROUP_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','PatientFirstName','MEMBER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','PatientId','MEMBER_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','PatientLastName','MEMBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','PatientMiddleName','MEMBER_MIDDLE_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','PatientSSN','MEMBER_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','ReimbursementDate','PAID_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','ServiceFrom','DATE_OF_FILL');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','SubscriberId','SUBSCRIBER_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','UserDefined1','ADJUSTMENT_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TuftsPharmaClaim','EmployeeMiddleName', 'SUBSCRIBER_MIDDLE_NAME');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDITuftsPharma_ClaimIns', 'GDITuftsPharma_ClaimIns', 'Tufts', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDITuftsPharma_ClaimIns','GDITuftsPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDITuftsPharma_ClaimIns', 'GDITuftsPharma_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\Tufts', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'hra_pharmacy_claim_*.lst', null, 'GDI', 'Tufts', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDITuftsPharma_ClaimIns', 'GDITuftsPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TuftsPharma_schema.xml', 'GDI', 'Tufts', 'TuftsPharmaClaim', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDITuftsPharma_ClaimIns', 'GDITuftsPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'hra_pharmacy_claim_*.lst', null, 'GDI', 'Tufts', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDITuftsPharma_ClaimIns','GDITuftsPharma_ClaimIns','Y','Y');


