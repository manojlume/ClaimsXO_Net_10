--ModaHealth Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_ModaHealthClaim','Claim','HSAB_ModaHealthClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ClaimNumber','CLAIMNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','EmployeeFirstName','SUBSCRIBERFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','EmployeeLastName','SUBSCRIBERLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','GroupId','EMPLOYERGROUPID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','PatientFirstName','CLAIMANTFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','PatientLastName','CLAIMANTLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','PayorId','EMPLOYEEID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ProviderId', 'PROVIDERTAXID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ProviderName','PROVIDERNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ServiceFrom', 'BEGINDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ServiceTo', 'ENDDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','SubscriberId', 'SUBSCRIBERID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','TotalPatientLiability', 'PATIENTLIABILITY');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'ModaHealth', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_ModaHealth_ClaimIns','HSABank_ModaHealth_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\ModaHealth', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_ModaHealth_*_HSAB_Claims_*.csv', null, 'HSAB', 'ModaHealth', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'ModaHealth_schema.xml', 'HSAB', 'ModaHealth', 'HSAB_ModaHealthClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_ModaHealth_*_HSAB_Claims_*.csv', null, 'HSAB', 'ModaHealth', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_ModaHealth_ClaimIns','HSABank_ModaHealth_ClaimIns','Y','Y');
