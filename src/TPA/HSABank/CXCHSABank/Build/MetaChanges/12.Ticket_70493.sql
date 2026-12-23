--VSP Vision Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_VSPVisionClaim','Claim','HSAB_VSPVisionClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','ClaimNumber','CLMNBR');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','DependencyCode','PATRELCD');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','DivisionId','DIVPRCDID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','EmployeeFirstName','MBRFNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','EmployeeLastName','MBRLNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','GroupId','GRPBILLID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','PatientFirstName','PATFNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','PatientLastName','PATLNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','PayorId','MBRID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','ServiceFrom', 'SVCDT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','TotalPatientLiability','PATEXP');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'VSP', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_VSP_Vision_ClaimIns','HSABank_VSP_Vision_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\VSP', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_VSP_624745_HSAB_Claims_*.txt', null, 'HSAB', 'VSP', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'VSP_Vision_schema.xml', 'HSAB', 'VSP', 'HSAB_VSPVisionClaim', 'V');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_VSP_624745_HSAB_Claims_*.txt', null, 'HSAB', 'VSP', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_VSP_Vision_ClaimIns','HSABank_VSP_Vision_ClaimIns','Y','Y');
