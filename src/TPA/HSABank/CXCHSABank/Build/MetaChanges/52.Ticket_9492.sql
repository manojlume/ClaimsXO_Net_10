--Ameritas Dental Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('AmeritasDentalClaim','Claim','AmeritasClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','AmtAllowed','ALLOWEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','AmtCharged','BILLEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','AmtPaid','PAIDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ClaimNumber','CLAIMNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','CoIns','COINSURANCE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','Deductible','DEDUCTIBLE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','DependencyCode','PATIENTRELATION');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','DisallowedReasonCode','REASONDENIED');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','EmployeeFirstName','EMPLOYEEFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','EmployeeLastName','EMPLOYEELASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','OverBeyond','EXCLUDEDBYMAXIMUM');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientFirstName','PATIENTFIRSTNAME'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientDOB','PATIENTDATEOFBIRTH');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientGender','PATIENTGENDER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientLastName','PATIENTLASTNAME'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PayorId','EMPLOYEESSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PlanId','POLICYNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ProcedureCode','ADAPROCEDURECODE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ProviderId','PROVIDERTAXID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ProviderName','PROVIDERNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ServiceFrom', 'DATEOFSERVICE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','UserDefined1', 'DENIEDAMOUNT');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'Ameritas', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Ameritas_Dental_ClaimIns','HSABank_Ameritas_Dental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Ameritas', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Ameritas_275323_HSAB_Claims_*.txt', null, 'HSAB', 'Ameritas', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Ameritas_Dental_schema.xml', 'HSAB', 'Ameritas', 'AmeritasClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Ameritas_275323_HSAB_Claims_*.txt', null, 'HSAB', 'Ameritas', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Ameritas_Dental_ClaimIns','HSABank_Ameritas_Dental_ClaimIns','Y','Y');



-- Alert for missing feeds
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_%_Ameritas_275323_HSAB_Claims_%.txt', null, 'HSAB', 'Ameritas', null, null)