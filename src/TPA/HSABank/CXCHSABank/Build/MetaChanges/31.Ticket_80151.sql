
-- DeltaDentalMN

insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalMNClaim','Claim','DeltaDentalMNClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','AdjustmentType','Adjustment_Claim_Ind');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','GroupId','Group_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','PatientFirstName','Patient_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','PatientLastName','Patient_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','PayorId','Subscriber_Primary_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ProcedureCode','Procedure_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ReimbursementDate','Claim_Process_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ServiceFrom','Date_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','SubscriberId','Subscriber_Alternate_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','TotalPatientLiability','Patient_Responsibility_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','UserDefined1','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','UserDefined2','Coinsurance_Amount');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'DeltaDentalMN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalMN_ClaimIns','HSABank_DeltaDentalMN_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalMN', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMN_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMN', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalMN_schema.xml', 'HSAB', 'DeltaDentalMN', 'DeltaDentalMNClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMN_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMN', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalMN_ClaimIns','HSABank_DeltaDentalMN_ClaimIns','Y','Y');
