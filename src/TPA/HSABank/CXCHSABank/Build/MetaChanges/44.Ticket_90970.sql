-- DeltaDental

insert into CXCMapMaster (MapId, TableName, MapType) values ('HSAB_DeltaDentalClaim', 'Claim', 'HSAB_DeltaDentalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'AdjustmentType', 'Adjustment_Flag');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'ClaimNumber', 'Carrier_Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'CoIns', 'Patient_Responsibility_CoInsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'Copay', 'Patient_Responsibility_CoPay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'Deductible', 'Patient_Responsibility_Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'GroupId', 'Client_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'PayorId', 'Participant_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'ServiceFrom', 'Date_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'ServiceTypeCode', 'Transaction_Code');

insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'DeltaDental', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) values ('HSABank_DeltaDental_ClaimIns','HSABank_DeltaDental_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDental', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_GMR537_DDInsCo_201670_HSAB_Claims_*.txt', 'DeltaDental_schema.xml', 'HSAB', 'DeltaDental', 'HSAB_DeltaDentalClaim');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'DeltaDental_schema.xml', 'HSAB', 'DeltaDental', 'HSAB_DeltaDentalClaim');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_GMR537_DDInsCo_201670_HSAB_Claims_*.txt', NULL, 'HSAB', 'DeltaDental', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) values ('HSABank_DeltaDental_ClaimIns','HSABank_DeltaDental_ClaimIns','Y','Y');
