
-- Cigna Medical Claim insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('CignaMedicalClaim','Claim','CignaMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','GroupId','AccountNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','PayorId','SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ProviderId','ServicingProviderTaxId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ProviderName','BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ServiceFrom','FromDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ServiceTo','ToDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ServiceTypeCode','CoverageCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','TotalPatientLiability','PatientResponsibility');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'Cigna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CignaMedical_ClaimIns','HSABank_CignaMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Cigna', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Cigna_538332_HSAB_Claims_*.txt', null, 'HSAB', 'Cigna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Cigna_Medical_schema.xml', 'HSAB', 'Cigna', 'CignaMedicalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Cigna_538332_HSAB_Claims_*.txt', null, 'HSAB', 'Cigna', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CignaMedical_ClaimIns','HSABank_CignaMedical_ClaimIns','Y','Y');


