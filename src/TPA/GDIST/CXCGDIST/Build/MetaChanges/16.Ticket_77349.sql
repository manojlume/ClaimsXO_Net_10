
-- UHC CDD Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('UHCCDDMedicalClaim','Claim','UHCCDDMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','AdjustmentType','OMD_AdjType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ClaimNumber','OMD_ICN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ClaimRecordNum','OMD_LineNbr');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','CoIns','OMD_CoIns');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','Copay','OMD_Copay');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','Deductible','OMD_Ded');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','InNetwork','OMD_Network');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','Location','OMD_POS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientFirstName','OMD_FName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientId','OMD_PatientNbr');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientDOB','OMD_DOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientLastName','OMD_LName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PayorId','OMD_EESSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProcedureCode','OMD_Filler10');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderAddress1','OMD_PayAddr');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderAddress2','OMD_Filler1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderCity','OMD_PayCt');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderId','OMD_PayId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderName','OMD_ProvName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderState','OMD_PayState');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderZip','OMD_PayZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ReimbursementDate','OMD_DatePROC');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ServiceFrom','OMD_FST_DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ServiceTo','OMD_LST_DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ServiceTypeCode','OMD_ServiceCD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','UserDefined1','OMD_Trans');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','UserDefined3','OMD_Payprov');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','UserDefined8','OMD_PatResp');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDISTUHCCDDMedical_ClaimIns', 'GDISTUHCCDDMedical_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDISTUHCCDDMedical_ClaimIns','GDISTUHCCDDMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTUHCCDDMedical_ClaimIns', 'GDISTUHCCDDMedical_ClaimIns', 'PULL', 1, 'ftp\GDI\GDIST\tocxc\claims\UHC', 'staging\GDIST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_*_559_*.txt', null, 'GDIST', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDISTUHCCDDMedical_ClaimIns', 'GDISTUHCCDDMedical_ClaimIns', 'INSERT_MEDICAL_CDD_CLAIM', 2, 'staging\GDIST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHC_CDD_Medical_schema.xml', 'GDIST', 'UHC', 'UHCCDDMedicalClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTUHCCDDMedical_ClaimIns', 'GDISTUHCCDDMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\GDIST\in\claims', 'archive\GDIST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_*_559_*.txt', null, 'GDIST', 'UHC', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDISTUHCCDDMedical_ClaimIns','GDISTUHCCDDMedical_ClaimIns','Y','Y');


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
VALUES ('GDISTUHCCDDPharma_ClaimIns', 'GDISTUHCCDDPharma_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDISTUHCCDDPharma_ClaimIns','GDISTUHCCDDPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTUHCCDDPharma_ClaimIns', 'GDISTUHCCDDPharma_ClaimIns', 'PULL', 1, 'ftp\GDI\GDIST\tocxc\claims\UHC', 'staging\GDIST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_560_*.txt', null, 'GDIST', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDISTUHCCDDPharma_ClaimIns', 'GDISTUHCCDDPharma_ClaimIns', 'INSERT_PHARMA_CDD_CLAIM', 2, 'staging\GDIST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHC_CCD_Pharma_Schema.xml', 'GDIST', 'UHC', 'UHCCDDPharmaClaim', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTUHCCDDPharma_ClaimIns', 'GDISTUHCCDDPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\GDIST\in\claims', 'archive\GDIST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_560_*.txt', null, 'GDIST', 'UHC', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDISTUHCCDDPharma_ClaimIns','GDISTUHCCDDPharma_ClaimIns','Y','Y');

