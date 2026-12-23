
--Medica Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_MedicaClaim','Claim','HSAB_MedicaClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','AdjustmentType','OriginalorAdjustedClaim');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ClaimNumber','ClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','Coins','CoinsuranceAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','Copay','CopaymentAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','Deductible','DeductibleAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','DependencyCode','MemberDependentCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','EmployeeFirstName','SubscriberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','EmployeeLastName','SubscriberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','EmployerName','GroupName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','GroupId','GroupNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientFirstName','MemberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientLastName','MemberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientId','MemberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientDOB','MemberDateofBirth');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderAddress1', 'ProviderAddress1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderAddress2', 'ProviderAddress2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderCity', 'ProviderCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderId', 'ProviderNPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderName','ProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderState','ProviderState');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderZip','ProviderZIPCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ReimbursementDate','PaidDate');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ServiceFrom', 'StartingDateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ServiceTo', 'EndingDateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','UserDefined2', 'CoordinationofBenefitsFlag');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','UserDefined3', 'ClaimType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','UserDefined4', 'PatientAccountNumber');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'Medica', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Medica_ClaimIns','HSABank_Medica_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Medica', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Medica_374512_HSAB_Claims_*.txt', null, 'HSAB', 'Medica', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Medica_schema.xml', 'HSAB', 'Medica', 'HSAB_MedicaClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Medica_374512_HSAB_Claims_*.txt', null, 'HSAB', 'Medica', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Medica_ClaimIns','HSABank_Medica_ClaimIns','Y','Y');
