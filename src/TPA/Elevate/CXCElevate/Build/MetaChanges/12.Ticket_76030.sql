-- Elevate Excellus Pharma Claim Insert
INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('ExcellusPharmaClaim','Claim','ExcellusPharmaClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AdjustmentType','ExcellusClaimAdjustmentSequenceNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AmtAllowed','ExcellusAllowedAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AmtCharged','MIBilledAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AmtPaid','MIPaidAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ClaimNumber','ExcellusClaimID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','Copay','MICopayAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','Deductible','MIDeductibleAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','TotalPatientLiability','MIOutofPocketAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','GroupId','GroupID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','EmployeeFirstName','SubscriberName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','EmployerName','ExcellusGroupName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientFirstName','MIMemberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientLastName','MIMemberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientId','MIMemberDependentNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientSSN','MemberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientGender','MIGender');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderAddress1','MIPharmacyAddress');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderCity','MIPharmacyCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderId','MIPharmacyTaxID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderName','MIPharmacyName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderNum','MISubmittedVendorID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderState','MIPharmacyState');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderZip','MIPharmacyZipCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','SubscriberId','MIMemberSubscriberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','UserDefined4','SubscriberDateofBirth');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','UserDefined5','MIDateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','UserDefined8','ExcellusPaidDate');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'EXCELLUS', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ElevateExcellusPharma_ClaimIns','ElevateExcellusPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'PULL', 1, 'ftp\Elevate\tocxc\claims\EXCELLUS', 'staging\Elevate\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Rx *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\Elevate\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Excellus_PharmaClaimRecord_schema.xml', 'Elevate', 'EXCELLUS', 'ExcellusPharmaClaim','P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\Elevate\in\claims', 'archive\Elevate\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Rx *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ElevateExcellusPharma_ClaimIns','ElevateExcellusPharma_ClaimIns','Y','Y');

