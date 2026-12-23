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
VALUES ('GDIMVPPharma_ClaimIns', 'GDIMVPPharma_ClaimIns', 'MVP', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIMVPPharma_ClaimIns','GDIMVPPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIMVPPharma_ClaimIns', 'GDIMVPPharma_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\MVP', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Flores_FloresRx_PC_493.*.txt', null, 'GDI', 'MVP', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDIMVPPharma_ClaimIns', 'GDIMVPPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'MVPPharma_schema.xml', 'GDI', 'MVP', 'MVPPharmaClaim', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIMVPPharma_ClaimIns', 'GDIMVPPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Flores_FloresRx_PC_493.*.txt', null, 'GDI', 'MVP', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIMVPPharma_ClaimIns','GDIMVPPharma_ClaimIns','Y','Y');
