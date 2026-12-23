-- Cigna Medical Claim insert
-- Note: GDI & HSAB sahred the same layout for Cigna, but we need to map AccountNumber with EIN in GDI, where in HSAB we mapped with GroupId, hence we named MapId as GDICignaClaim
insert into CXCMapMaster (MapId, TableName, MapType) Values('GDICignaClaim','Claim','GDICignaClaim'); 

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','EIN','AccountNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','PayorId','SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','ProviderId','ServicingProviderTaxId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','ProviderName','BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','ServiceFrom','FromDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','ServiceTo','ToDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','ServiceTypeCode','CoverageCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICignaClaim','TotalPatientLiability','PatientResponsibility');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDI_CignaMedical_ClaimIns', 'GDI_CignaMedical_ClaimIns', 'Cigna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDI_CignaMedical_ClaimIns','GDI_CignaMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_CignaMedical_ClaimIns', 'GDI_CignaMedical_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\Cigna', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Cigna_Med*.txt', null, 'GDI', 'Cigna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_CignaMedical_ClaimIns', 'GDI_CignaMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CignaMedical_schema.xml', 'GDI', 'Cigna', 'GDICignaClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_CignaMedical_ClaimIns', 'GDI_CignaMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Cigna_Med*.txt', null, 'GDI', 'Cigna', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDI_CignaMedical_ClaimIns','GDI_CignaMedical_ClaimIns','Y','Y');

