-- BCBSKC Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('BCBSKCClaim', 'Claim', 'BCBSKCClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'AdjustmentType', 'Adjustment_Flag');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ClaimNumber', 'Carrier_Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'Copay', 'Patient_Responsibility_CoPay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'Coins', 'Patient_Responsibility_Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'Deductible', 'Patient_Responsibility_Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'EmployeeFirstName', 'Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'EmployeeLastName', 'Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'GroupId', 'Client_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'PatientFirstName', 'Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'PatientLastName', 'Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'PayorId', 'Participant_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderAddress1', 'Provider_Address_Line_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderAddress2', 'Provider_Address_Line_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderCity', 'Provider_Address_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderName', 'Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderState', 'Provider_Address_State_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderZip', 'Provider_Address_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ReimbursementDate', 'Process_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ServiceFrom', 'Date_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ServiceTypeCode', 'Transaction_Code');


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'BCBSKC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_BCBSKC_ClaimIns','HSABank_BCBSKC_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSKC', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSKC_403294_HSAB_Claims_*.txt', 'BCBSKC_Medical_schema.xml', 'HSAB', 'BCBSKC', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSKC_Medical_schema.xml', 'HSAB', 'BCBSKC', 'BCBSKCClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSKC_403294_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSKC', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_BCBSKC_ClaimIns','HSABank_BCBSKC_ClaimIns','Y','Y');

