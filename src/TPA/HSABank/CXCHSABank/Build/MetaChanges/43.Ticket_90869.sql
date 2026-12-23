-- Horizon BCBSNJ Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values ('HorizonBCBSNJMedicalClaim','Claim','HorizonBCBSNJMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','ClaimNumber','ClaimID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','GroupId','MainGroup');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','PatientFirstName','PatientName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','PayorId','SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','ProcedureCode','ProcedureCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','ProviderName','ProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','ServiceFrom', 'DateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','SubscriberId', 'SubscriberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HorizonBCBSNJMedicalClaim','TotalPatientLiability', 'TotalMemberLiability');

insert FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'HBCBCBSNJ', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns','HSABank_Horizon_BCBSNJ_Medical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\HBCBCBSNJ', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_HorizonBCBSNJ_173699_HSAB_Claims_*.txt', null, 'HSAB', 'HBCBCBSNJ', null);

insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HorizonBCBSNJ_Medical_schema.xml', 'HSAB', 'HBCBCBSNJ', 'HorizonBCBSNJMedicalClaim', 'H');

insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_HorizonBCBSNJ_173699_HSAB_Claims_*.txt', null, 'HSAB', 'HBCBCBSNJ', null);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns','HSABank_Horizon_BCBSNJ_Medical_ClaimIns','Y','Y');