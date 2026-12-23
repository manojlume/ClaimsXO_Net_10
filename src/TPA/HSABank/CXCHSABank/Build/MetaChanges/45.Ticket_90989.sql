-- DeltaDentalIL

insert into CXCMapMaster (MapId, TableName, MapType) values ('DeltaDentalILClaim', 'Claim', 'DeltaDentalILClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ClaimNumber', 'CLM_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ClaimRecordNum', 'LIN_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'DivisionId', 'GROUP_SUB');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'EmployeeFirstName', 'EMPLOYEE_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'EmployeeMiddleName', 'EMPLOYEE_MIDDLE_INIT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'EmployeeLastName', 'EMPLOYEE_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'GroupId', 'GROUP_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PatientFirstName', 'PATIENT_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PatientLastName', 'PATIENT_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PatientMiddleName', 'PAT_MID_INIT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PayorId', 'MEMBER_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProcedureCode', 'PROC_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderAddress1', 'PRVDR_ADR1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderAddress2', 'PRVDR_ADR2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderCity', 'PRVDR_CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderId', 'TAX_ID_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderName', 'PRVDR_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderState', 'PRVDR_STATE_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderZip', 'PRVDR_ZIP_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ReimbursementDate', 'CHECK_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'RenderingProviderLastName', 'PAYEE_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ServiceFrom', 'SERVICE_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'TotalPatientLiability', 'PATIENT_BALANCE');

insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'DeltaDentalIL', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_DeltaDentalIL_ClaimIns','HSABank_DeltaDentalIL_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalIL', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_ADR601_DDIL_954259_HSAB_Claims_*.txt', 'DeltaDentalIL_schema.xml', 'HSAB', 'DeltaDentalIL', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'DeltaDentalIL_schema.xml', 'HSAB', 'DeltaDentalIL', 'DeltaDentalILClaim', 'D');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_ADR601_DDIL_954259_HSAB_Claims_*.txt', NULL, 'HSAB', 'DeltaDentalIL', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_DeltaDentalIL_ClaimIns','HSABank_DeltaDentalIL_ClaimIns','Y','Y');