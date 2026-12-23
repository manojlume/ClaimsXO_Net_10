
--UHCCCD Pharma Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('UHCCDDPharmaClaim','Claim','UHCCDDPharmaClaim');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','AdjustmentType','ORX-CLAIM-STATUS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','AmtAllowed','ORX-COVERED');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','AmtCharged','ORX-CHARGE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ClaimNumber','ORX-RX-CLAIM-NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ClaimReceiptType','Claim-Status');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ClaimRecordNum','ORX-LINE-NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','CoIns','ORX-COINS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','Copay','ORX-COPAY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','Deductible','ORX-DED');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','EmployeeFirstName','ORX-PAY-NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','Location','ORX-POS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','PatientFirstName','ORX-PAT-FNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','PatientId','ORX-PATIENT-NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','PatientDOB','ORX-PAT-DOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','PatientGender','ORX-FILLER8');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','PatientLastName','ORX-PAT-LNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','PatientSSN','ORX-EMP-SSN-NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','PayorId','ORX-FILLER6');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ProviderAddress1','ORX-SRVC-PROV-ADDR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ProviderAddress2','ORX-FILLER4');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ProviderCity','ORX-SRVC-PROV-CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ProviderId','ORX-PROV-TIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ProviderName','ORX-SRVC-PROV-NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ProviderState','ORX-PROV-ST');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ProviderZip','ORX-PROV-ZIP');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ReimbursementDate','ORX-DATE-PROC');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ServiceFrom','ORX-FST-DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ServiceTo','ORX-LST-DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','ServiceTypeCode','ORX-SERVICE-CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','SubscriberId','ORX-PAY-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','UserDefined1','ORX-DISCOUNT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','UserDefined2','ORX-NETWORK');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','UserDefined3','ORX-PAY-PROV');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','UserDefined5','ORX-PAY-MEMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDPharmaClaim','UserDefined8','ORX-PAT-RESP');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIUHCCDDPharma_ClaimIns', 'GDIUHCCDDPharma_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIUHCCDDPharma_ClaimIns','GDIUHCCDDPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUHCCDDPharma_ClaimIns', 'GDIUHCCDDPharma_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\UHC', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_560_*.txt', null, 'GDI', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDIUHCCDDPharma_ClaimIns', 'GDIUHCCDDPharma_ClaimIns', 'INSERT_PHARMA_CDD_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHC_CCD_Pharma_Schema.xml', 'GDI', 'UHC', 'UHCCDDPharmaClaim', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUHCCDDPharma_ClaimIns', 'GDIUHCCDDPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_560_*.txt', null, 'GDI', 'UHC', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIUHCCDDPharma_ClaimIns','GDIUHCCDDPharma_ClaimIns','Y','Y');

