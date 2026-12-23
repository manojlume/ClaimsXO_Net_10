-- DeltaDentalKS

insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalKSClaim','Claim','DeltaDentalKSClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','AmtAllowed','Allowed_Claim_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','AmtCharged','Billed_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ClaimNumber','Claim_Hcc_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','CoIns','Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','DependencyCode','Edi_Relationship_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientFirstName','Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientGender','Member_Gender');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientLastName','Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientMiddleName','Member_Middle_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PayorId','Subscriber_Ssn_Nodash');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderAddress1','Provider_Office_Address');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderAddress2','Provider_Office_Address2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderCity','Provider_Office_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderName','Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderState','Provider_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderZip','Provider_Office_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ServiceFrom','Service_Start_Date_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ServiceTypeCode','Miscellaneous1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','TotalPatientLiability','Net_Member_Resp_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','UserDefined6','First_Adjudication_Date');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'DeltaDentalKS', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalKS_ClaimIns','HSABank_DeltaDentalKS_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalKS', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDKS_521306_HSAB_*_Claims_*.txt', null, 'HSAB', 'DeltaDentalKS', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalKS_schema.xml', 'HSAB', 'DeltaDentalKS', 'DeltaDentalKSClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDKS_521306_HSAB_*_Claims_*.txt', null, 'HSAB', 'DeltaDentalKS', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalKS_ClaimIns','HSABank_DeltaDentalKS_ClaimIns','Y','Y');
