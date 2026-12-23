
--GDI UltraBenefits Meta data

insert into CXCMapMaster (MapId, TableName, MapType) Values('UltraBenefitsMedicalClaim','Claim','UltraBenefitsMedicalClaim');

 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ClaimNumber','claim');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ClaimRecordNum','Service_Line');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','CoIns','Total_Coinsurance'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','Copay','Total_Copay');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','Deductible','Total_Deduct');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','DependencyCode','Relationship');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','EIN','Group_Nbr');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','EmployeeFirstName','Employee_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','EmployeeLastName','Employee_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','InNetwork','In_Out_Network');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','PatientFirstName','Dep_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','PatientLastName','Dep_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','PatientSSN','Patient_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','PayorId','Essn');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProcedureCode','S1proc');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderAddress1','Addr1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderAddress2','Addr2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderCity','City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderFirstName','Provider_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderId','Taxid');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderLastName','Provider_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderName','Office_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderState','State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ProviderZip','Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ReimbursementType','AdjustmentType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ServiceFrom','Service_From');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ServiceTo','Service_Thru');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','ServiceTypeCode','Product');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','SubscriberId','Cert');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UltraBenefitsMedicalClaim','UserDefined1','Total_Patient_Resp');

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIUltraBenefitsMedical_ClaimIns', 'GDIUltraBenefitsMedical_ClaimIns', 'UB', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIUltraBenefitsMedical_ClaimIns','GDIUltraBenefitsMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUltraBenefitsMedical_ClaimIns', 'GDIUltraBenefitsMedical_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\UB', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Ultra_Claim_*.csv', null, 'GDI', 'UB', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType])  
VALUES ('GDIUltraBenefitsMedical_ClaimIns', 'GDIUltraBenefitsMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UltraBenefitsMedical_schema.xml', 'GDI', 'UB', 'UltraBenefitsMedicalClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUltraBenefitsMedical_ClaimIns', 'GDIUltraBenefitsMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Ultra_Claim_*.csv', null, 'GDI', 'UB', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIUltraBenefitsMedical_ClaimIns','GDIUltraBenefitsMedical_ClaimIns','Y','Y');
