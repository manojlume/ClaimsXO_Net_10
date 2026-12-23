--Anthem Vision Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_AnthemVisionClaim','Claim','HSAB_AnthemVisionClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','AdjustmentType','AdjustmentIndicator');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','ClaimNumber','ClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','DependencyCode','PatientRelationship');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','EmployeeFirstName','SubscriberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','EmployeeMiddleName','SubscriberMiddleInitial');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','EmployeeLastName','SubscriberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','GroupId','WDSGroupNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PatientFirstName','PatientFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PatientLastName','PatientLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PatientMiddleName','PatientMiddleInitial');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_AnthemVisionClaim','ProcedureCode','ProcedureCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_AnthemVisionClaim','ProviderName','ProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','ServiceFrom', 'DateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','ServiceTypeCode', 'ClaimType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','SubscriberId', 'SubscriberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','TotalPatientLiability','PatientOwesAmount');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'Anthem', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Anthem_Vision_ClaimIns','HSABank_Anthem_Vision_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Anthem', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Anthem_699086_HSAB_Claims_*.txt', null, 'HSAB', 'Anthem', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Anthem_Vision_schema.xml', 'HSAB', 'Anthem', 'HSAB_AnthemVisionClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Anthem_699086_HSAB_Claims_*.txt', null, 'HSAB', 'Anthem', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Anthem_Vision_ClaimIns','HSABank_Anthem_Vision_ClaimIns','Y','Y');