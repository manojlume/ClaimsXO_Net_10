-- MVP Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('MVPMedicalClaim','Claim','MVPMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','AdjClaimNumber','Corrected_Claim_Identifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ClaimNumber','Claim_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ClaimRecordNum','Claim_Sequence_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','CoIns','CoInsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','EIN','Group_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','EmployerName','Group_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','PatientFirstName','First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','PatientId','Member_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','PatientLastName','Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','PatientSSN','Member_Social_Security_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','PayorId','Subscriber_Social_Security_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ProviderAddress1','Payee_Address');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ProviderAddress2','Payee_Address_Line2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ProviderCity','Payee_Address_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ProviderName','Payee_Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ProviderState','Payee_Address_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ProviderZip','Payee_Address_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ReimbursementDate','Claim_Paid_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ServiceFrom','From_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ServiceTo','To_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','ServiceTypeCode','Detail_Record_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','UserDefined1','Claim_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','UserDefined2','Payee_Assignment_Indicator');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','UserDefined3','Product_Identifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','UserDefined4','Ajusted_Claim_Identifier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPMedicalClaim','UserDefined5','Claim_Status');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDISTMVPMedical_ClaimIns', 'GDISTMVPMedical_ClaimIns', 'MVP', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDISTMVPMedical_ClaimIns','GDISTMVPMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTMVPMedical_ClaimIns', 'GDISTMVPMedical_ClaimIns', 'PULL', 1, 'ftp\GDI\GDIST\tocxc\claims\MVP', 'staging\GDIST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Flores_FloresMed_MC_491.*.txt', null, 'GDIST', 'MVP', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDISTMVPMedical_ClaimIns', 'GDISTMVPMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\GDIST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'MVPMedical_schema.xml', 'GDIST', 'MVP', 'MVPMedicalClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTMVPMedical_ClaimIns', 'GDISTMVPMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\GDIST\in\claims', 'archive\GDIST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Flores_FloresMed_MC_491.*.txt', null, 'GDIST', 'MVP', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDISTMVPMedical_ClaimIns','GDISTMVPMedical_ClaimIns','Y','Y');



-- MVP Pharma Claim Insert


insert into CXCMapMaster (MapId, TableName, MapType) Values('MVPPharmaClaim','Claim','MVPPharmaClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','AdjustmentType','ClaimStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','ClaimNumber','ClaimID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','Copay','PatientCopay');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','Deductible','PatientDeductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','DependencyCode','PatientRelationship');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','EIN','GroupID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','EmployerName','GroupName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','PatientId','MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','PayorId','SocialSecurityNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','ProviderName','PharmacyName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','ReimbursementDate','InvoiceDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','ServiceFrom','FillDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('MVPPharmaClaim','ServiceTypeCode','DetailRecordType');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDISTMVPPharma_ClaimIns', 'GDISTMVPPharma_ClaimIns', 'MVP', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDISTMVPPharma_ClaimIns','GDISTMVPPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTMVPPharma_ClaimIns', 'GDISTMVPPharma_ClaimIns', 'PULL', 1, 'ftp\GDI\GDIST\tocxc\claims\MVP', 'staging\GDIST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Flores_FloresRx_PC_493.*.txt', null, 'GDIST', 'MVP', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDISTMVPPharma_ClaimIns', 'GDISTMVPPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\GDIST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'MVPPharma_schema.xml', 'GDIST', 'MVP', 'MVPPharmaClaim', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTMVPPharma_ClaimIns', 'GDISTMVPPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\GDIST\in\claims', 'archive\GDIST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Flores_FloresRx_PC_493.*.txt', null, 'GDIST', 'MVP', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDISTMVPPharma_ClaimIns','GDISTMVPPharma_ClaimIns','Y','Y');
