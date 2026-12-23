--Anthem Decare Dental Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('AnthemDecareDentalClaim','Claim','AnthemDecareClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','AdjustmentType','Claim_Generation');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','AmtCharged','Charged_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ClaimNumber','Claim_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ClaimRecordNum','Procedure_Line_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','CoIns','Coinsurance_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','Deductible','Deductible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','EmployeeFirstName','Subscriber_First_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','EmployeeLastName','Subscriber_Last_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','GroupId','Group_Number'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PatientFirstName','Patient_First_Name'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PatientDOB','Patient_Date_Of_Birth'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PatientLastName','Patient_Last_Name'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PayorId','Subscriber_Primary_Id'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ProcedureCode','Procedure_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ReimbursementDate','Claim_Adjudication_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ServiceFrom', 'Date_Of_Service');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','SubscriberId', 'Subscriber_Alternate_Id');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','TotalPatientLiability', 'Patient_Responsibility_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','UserDefined1', 'Processing_Policy');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'AnthemDecare', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_AnthemDecare_Dental_ClaimIns','HSABank_AnthemDecare_Dental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\AnthemDecare', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Decare_3030879_HSAB_Claims_*.txt', null, 'HSAB', 'AnthemDecare', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AnthemDecare_Dental_schema.xml', 'HSAB', 'AnthemDecare', 'AnthemDecareClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Decare_3030879_HSAB_Claims_*.txt', null, 'HSAB', 'AnthemDecare', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_AnthemDecare_Dental_ClaimIns','HSABank_AnthemDecare_Dental_ClaimIns','Y','Y');
