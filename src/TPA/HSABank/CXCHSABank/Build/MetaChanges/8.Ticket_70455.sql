insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalVAClaim','Claim','DeltaDentalVAClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AdjClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AdjustmentType','Adjudication_Flag');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AmtAllowed','Covered_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AmtCharged','Provider_Submitted_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AmtPaid','Approved_Payment_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ClaimNumber','Original_Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','DivisionId','Client_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','GroupId','Group_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','OrgDeductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','PatientFirstName','Patient_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','PatientLastName','Patient_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','PayorId','Social_Security_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ProcedureCode','ICD9_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ProviderName','Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ReimbursementDate','Adjudication_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ServiceFrom','Start_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ServiceTo','End_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ServiceTypeCode','Claim_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','SubscriberId','Employee_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','TotalPatientLiability','Payment_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','UserDefined1','Code_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','UserDefined2','Code_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','UserDefined3','Prime_Plan_Payment_Amount');




INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'DeltaDentalVA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalVA_ClaimIns','HSABank_DeltaDentalVA_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalVA', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDVA_209261_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalVA', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalVA_schema.xml', 'HSAB', 'DeltaDentalVA', 'DeltaDentalVAClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDVA_209261_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalVA', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalVA_ClaimIns','HSABank_DeltaDentalVA_ClaimIns','Y','Y');


