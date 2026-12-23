--DeltaDentalCA Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_DeltaDentalCAClaim','Claim','HSAB_DeltaDentalCAClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AdjClaimNumber','DELTASEQUENCENBR');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AmtAllowed','TOTALALLOWED');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AmtCharged','TOTALCHARGEAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AmtPaid','PAIDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ClaimNumber','CLAIMNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ClaimRecordNum','ServiceLinenumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','CoIns','COINSURANCE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Copay','COPAY');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Deductible','DEDUCTIBLEAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','DependencyCode','PATIENTRELATIONSHIP');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','DivisionId','DIVISION');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','EmployeeFirstName','SUBSCRIBERFIRSTINITIAL');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','EmployeeLastName','SUBSCRIBERLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Groupid','GROUPNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','InNetwork','NETWORKINDICATOR');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientFirstName','PATIENTFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientLastName','PATIENTLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientDOB','PATIENTBIRTHDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientGender','PATIENTSGENDERCODE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientSSN','PatientSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PayorId','SUBSCRIBERSSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProcedureCode','PRIMARYPROCEDURECODE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Provider','ProviderNPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderAddress1','PROVIDERADDRESS');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderCity','PROVIDERCITY');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderFirstName','PROVIDERFIRST');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderLastName','PROVIDERLAST');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderId','PROVIDERTAXID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderNum','PROVIDERNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderState','PROVIDERSTATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderZip','PROVIDERZIP');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ReimbursementDate','PAIDDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ServiceFrom','FIRSTDATEOFSERVICE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ServiceTo','LASTDATEOFSERVICE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','TotalPatientLiability','PATIENTPAIDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined1','NUMBEROFSERVICES');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined2','DENIEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined3','LINECHARGEAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined4','ALLOWEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined5','COVEREDCHARGES');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined8','OTHERCARRIERAMOUNT');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'DeltaDentalCA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalCA_ClaimIns','HSABank_DeltaDentalCA_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalCA', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalCA_113955_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalCA', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalCA_schema.xml', 'HSAB', 'DeltaDentalCA', 'HSAB_DeltaDentalCAClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalCA_113955_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalCA', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalCA_ClaimIns','HSABank_DeltaDentalCA_ClaimIns','Y','Y');