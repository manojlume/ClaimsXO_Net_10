--CareFirst Medical Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('CareFirstMedicalClaim','Claim','CareFirstClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ClaimNumber','Carrier_Claim_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','Coins','CoInsurance_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','Copay','Copay_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','Deductible','Deductible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','DivisionId','Client_Id');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','PayorId','Participant_Id');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderId','Provider_NPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderName','Provider_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderAddress1','Provider_Address1'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderAddress2','Provider_Address2'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderCity','Provider_City'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderState','Provider_State'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderZip','Provider_ZipCode'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ReimbursementType','Adjustment_Flag');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ReimbursementDate','Process_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ServiceFrom', 'Date_Of_Service');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ServiceTypeCode', 'Transaction_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','UserDefined1', 'Carrier_Id');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'CareFirst', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CareFirst_Medical_ClaimIns','HSABank_CareFirst_Medical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\CareFirst', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CareFirst_589312_HSAB_Claims_*.txt', null, 'HSAB', 'CareFirst', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CareFirst_Medical_schema.xml', 'HSAB', 'CareFirst', 'CareFirstClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CareFirst_589312_HSAB_Claims_*.txt', null, 'HSAB', 'CareFirst', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CareFirst_Medical_ClaimIns','HSABank_CareFirst_Medical_ClaimIns','Y','Y');
