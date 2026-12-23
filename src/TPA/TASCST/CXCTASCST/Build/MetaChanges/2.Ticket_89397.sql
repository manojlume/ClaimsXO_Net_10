-- Insert TASC Carrier Claim.

insert into CXCMapMaster (MapId, TableName, MapType) Values('TASCSTCarrierClaim','Claim','TASCSTCarrierClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','PayorId','EmployeeSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','EmployeeFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','EmployeeLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','PatientSSN','PatientSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','DependencyCode','RelationshipToEmployeeCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','EIN','EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ClaimRecordNum','ServiceLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ReimbursementType','AdjustmentType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ServiceFrom','ServiceBeginDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','Deductible','DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','CoIns','CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','TotalPatientLiability','PatientResponsibility');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ServiceType','Channel');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderName','ProviderFacilityName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderFirstName','ProviderFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderLastName','ProviderLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderId', 'ProviderTaxID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderAddress1', 'ProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderAddress2', 'ProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderCity', 'ProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderState', 'ProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProviderZip', 'ProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','ProcedureCode', 'ProcedureCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTCarrierClaim','InNetwork', 'InNetwork');


 -- Delta Dental ClaimIns Lifecycle
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCSTDeltaDental_ClaimIns', 'TASCSTDeltaDental_ClaimIns', 'DELDEN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTDeltaDental_ClaimIns', 'TASCSTDeltaDental_ClaimIns', 'PULL', 1, 'ftp\TASC\STXO\tocxc\claims\DELDEN', 'staging\TASCST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_DeltaDental_*.csv', null, 'TASCST', 'DELDEN', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTDeltaDental_ClaimIns', 'TASCSTDeltaDental_ClaimIns', 'INSERT_CLAIM', 2, 'staging\TASCST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TASCST_Carrier_ClaimRecord_schema.xml', 'TASCST', 'DELDEN', 'TASCSTCarrierClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTDeltaDental_ClaimIns', 'TASCSTDeltaDental_ClaimIns', 'ARCHIVE', 3, 'staging\TASCST\in\claims', 'archive\TASCST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_DeltaDental_*.csv', null, 'TASCST', 'DELDEN', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCSTDeltaDental_ClaimIns','TASCSTDeltaDental_ClaimIns','Y','Y');