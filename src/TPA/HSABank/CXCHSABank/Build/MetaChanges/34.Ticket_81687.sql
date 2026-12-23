-- DeltaDentalMI

insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalMIClaim','Claim','DeltaDentalMIClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','AdjustmentType','ADJUSTMENT_CLAIM_IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ClaimNumber','CLAIM_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ClaimRecordNum','SERVICE_LINE_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','DivisionId','SUBCLIENT_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','EmployeeFirstName','SUBSCRIBER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','EmployeeLastName','SUBSCRIBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','GroupId','CLIENT_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','PatientFirstName','PERSON_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','PatientLastName','PERSON_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','PayorId','SUBSCRIBER_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ProcedureCode','PROCEDURE_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ReimbursementDate','PAID_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ServiceFrom','DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','TotalPatientLiability','PATIENT_PAY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','UserDefined1','CLAIM_TYPE');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'DeltaDentalMN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalMI_ClaimIns','HSABank_DeltaDentalMI_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalMI', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalOfMI_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMI', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalMI_schema.xml', 'HSAB', 'DeltaDentalMI', 'DeltaDentalMIClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalOfMI_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMI', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalMI_ClaimIns','HSABank_DeltaDentalMI_ClaimIns','Y','Y');
