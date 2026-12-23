--EyeMed Vision Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_EyeMedVisionClaim','Claim','HSAB_EyeMedVisionClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','ClaimNumber','CLAIM_NUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','EmployeeFirstName','PARTICIPANT_FIRST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','EmployeeMiddleName','PARTICIPANT_MIDDLE_INITIAL');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','EmployeeLastName','PARTICIPANT_LAST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','GroupId','EMPLOYER_TAX_ID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PatientFirstName','PATIENT_FIRST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PatientLastName','PATIENT_LAST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PatientMiddleName','PATIENT_MIDDLE_INITIAL');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PayorId','PARTICIPANT_SSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderAddress1','PROVIDER_ADDRESS1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderAddress2','PROVIDER_ADDRESS2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderCity','PROVIDER_CITY');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderName','PROVIDER_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderState','PROVIDER_STATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderZip','PROVIDER_ZIP');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','ServiceFrom', 'SERVICE_START_DATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','TotalPatientLiability','CLAIM_AMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','UserDefined1','CLAIM_TYPE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','UserDefined2','PROVIDER_COUNTRY');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'EyeMed', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_EyeMed_Vision_ClaimIns','HSABank_EyeMed_Vision_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\EyeMed', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_OLI411_EyeMed_895452_HSAB_Claims_*.csv', null, 'HSAB', 'EYEMED', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'EyeMed_Vision_schema.xml', 'HSAB', 'EYEMED', 'HSAB_EyeMedVisionClaim', 'V');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_OLI411_EyeMed_895452_HSAB_Claims_*.csv', null, 'HSAB', 'EYEMED', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_EyeMed_Vision_ClaimIns','HSABank_EyeMed_Vision_ClaimIns','Y','Y');
