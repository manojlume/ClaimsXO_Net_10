-- Elevate Excellus BSBC Medical Claim Insert
INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('ExcellusMedicalClaim','Claim','ExcellusMedicalClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AdjustmentType','AdjustmentSeqNbr');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AmtAllowed','AllowableAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AmtCharged','AmountCharged');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AmtPaid','LineItemPaidAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ClaimNumber','ClaimID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ClaimRecordNum','Line-ItemSequenceNumber'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','CoIns','CoinsuranceAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','Copay','CopayAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','Deductible','DeductibleAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','EIN','GroupID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','EmployeeFirstName','SubscriberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','EmployeeLastName','SubscriberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','EmployerName','GroupName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','InNetwork','ProviderNetworkStatus');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientFirstName','MemberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientLastName','MemberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientId','Suffix');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientSSN','MemberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientGender','GenderCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderAddress1','AddressLine1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderAddress2','AddressLine2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderCity','AddressCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderId','PayeeProviderTaxID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderName','PayeeProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderNum','PayeeProviderNationalPractitionerID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderState','ProviderAddressStateCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderZip','ProviderAddressZipCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ReimbursementDate','ClaimPaidDateKey');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ServiceFrom','ServiceFromDateKey');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ServiceTo','ServiceToDateKey');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ServiceTypeCode','ClaimTypeDescription');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','SubscriberId','SubscriberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined1','ClaimPayeeCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined2','PatientAccountNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined3','PayeeProviderIdentifier');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined4','BirthDate');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'EXCELLUS', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ElevateExcellusMedical_ClaimIns','ElevateExcellusMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'PULL', 1, 'ftp\Elevate\tocxc\claims\EXCELLUS', 'staging\Elevate\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Medical *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\Elevate\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Excellus_MedicalClaimRecord_schema.xml', 'Elevate', 'EXCELLUS', 'ExcellusMedicalClaim','H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\Elevate\in\claims', 'archive\Elevate\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Medical *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ElevateExcellusMedical_ClaimIns','ElevateExcellusMedical_ClaimIns','Y','Y');

