-- Cigna Dental Claim insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('CignaDentalClaim','Claim','CignaDentalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ClaimRecordNum','ClaimLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','GroupId','AccountNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','PayorId','SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ProviderId','ServicingProviderTaxId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ProviderName','BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ServiceFrom','FromDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ServiceTo','ToDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ServiceTypeCode','CoverageCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','TotalPatientLiability','PatientResponsibility');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'Cigna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CignaDental_ClaimIns','HSABank_CignaDental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Cigna', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CIGNA_538332_HSAB_DEN_Claims_*.txt', null, 'HSAB', 'Cigna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Cigna_Dental_schema.xml', 'HSAB', 'Cigna', 'CignaDentalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CIGNA_538332_HSAB_DEN_Claims_*.txt', null, 'HSAB', 'Cigna', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CignaDental_ClaimIns','HSABank_CignaDental_ClaimIns','Y','Y');