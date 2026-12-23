--BSNENYPharmaClaim Pharma Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('BSNENYPharmaClaim','Claim','BSNENYPharmaClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','AdjustmentType','ClaimStatusCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','ClaimNumber','ClaimIdentifier');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','Copay','ClaimLineTotalCopaymentAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','Deductible','ClaimLineTotalDeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','DivisionId','SubgroupIdentifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','EIN','GroupID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','EmployerName','GroupName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','PatientFirstName','MemberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','PatientId','MemberIdentifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','PatientLastName','MemberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','PatientSSN','MemberSocialSecurityNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','PayorId','SubscriberSocialSecurityNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','ProviderId','ClaimServiceProviderIdentifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','ProviderName','ClaimServiceProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','ReimbursementDate','ClaimPaidDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','ServiceFrom','ClaimServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','ServiceTo','ClaimServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','SubscriberId','SubscriberIdentifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYPharmaClaim','UserDefined1','ClassIdentifier');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIBSNENYPharmaClaim_ClaimIns', 'GDIBSNENYPharmaClaim_ClaimIns', 'BSNENY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIBSNENYPharmaClaim_ClaimIns','GDIBSNENYPharmaClaim_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIBSNENYPharmaClaim_ClaimIns', 'GDIBSNENYPharmaClaim_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\BSNENY', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDI_BSNENY_*_Rx_Claim_*.csv', null, 'GDI', 'BSNENY', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDIBSNENYPharmaClaim_ClaimIns', 'GDIBSNENYPharmaClaim_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'BSNENYPharma_schema.xml', 'GDI', 'BSNENY', 'BSNENYPharmaClaim','P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIBSNENYPharmaClaim_ClaimIns', 'GDIBSNENYPharmaClaim_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDI_BSNENY_*_Rx_Claim_*.csv', null, 'GDI', 'BSNENY', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIBSNENYPharmaClaim_ClaimIns','GDIBSNENYPharmaClaim_ClaimIns','Y','Y');


--BSNENYMedicalClaim Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('BSNENYMedicalClaim','Claim','BSNENYMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','AdjustmentType','AdjustmentRecordIndicator');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ClaimNumber','ClaimID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ClaimRecordNum','ClaimLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','CoIns','ClaimLineCoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','Copay','ClaimLineCopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','Deductible','ClaimLineDeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','DivisionId','SubgroupIdentifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','EIN','GroupID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','EmployerName','GroupName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','PatientFirstName','MemberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','PatientId','MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','PatientLastName','MemberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','PatientSSN','MemberSocialSecurityNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','PayorId','SubscriberSocialSecurityNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ProviderAddress1','ProviderPrimaryAddressLine1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ProviderAddress2','ProviderPrimaryAddressLine2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ProviderCity','ProviderPrimaryAddressCityName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ProviderId','ClaimServiceProviderIdentifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ProviderName','ProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ProviderState','ProviderPrimaryAddressStateCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ProviderZip','ProviderPrimaryAddressPostalCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ReimbursementDate','TransactionPaidDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','ServiceFrom','FirstServiceDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','','LastServiceDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','SubscriberId','SubscriberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','UserDefined1','ClassIdentifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('BSNENYMedicalClaim','UserDefined2','CurrentClaimIndicator');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIBSNENYMedicalClaim_ClaimIns', 'GDIBSNENYMedicalClaim_ClaimIns', 'BSNENY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIBSNENYMedicalClaim_ClaimIns','GDIBSNENYMedicalClaim_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIBSNENYMedicalClaim_ClaimIns', 'GDIBSNENYMedicalClaim_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\BSNENY', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDI_BSNENY_*_Med_Claim_*.csv', null, 'GDI', 'BSNENY', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDIBSNENYMedicalClaim_ClaimIns', 'GDIBSNENYMedicalClaim_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'BSNENYMedical_schema.xml', 'GDI', 'BSNENY', 'BSNENYMedicalClaim','H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIBSNENYMedicalClaim_ClaimIns', 'GDIBSNENYMedicalClaim_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDI_BSNENY_*_Med_Claim_*.csv', null, 'GDI', 'BSNENY', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIBSNENYMedicalClaim_ClaimIns','GDIBSNENYMedicalClaim_ClaimIns','Y','Y');

