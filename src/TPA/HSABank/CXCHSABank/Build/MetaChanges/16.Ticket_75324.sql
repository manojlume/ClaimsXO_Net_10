

--CollectiveHealth Pharma

insert into CXCMapMaster (MapId, TableName, MapType) Values('CollectiveHealthPharmaClaim','Claim','CollectiveHealthPharmaClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ClaimNumber','ClaimExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','PatientId','DependentExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','SubscriberId','InsuredExternalObjectId');   
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','PayorId','InsuredSSN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','PatientFirstName','PatientName_FirstName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','PatientMiddleName','PatientName_MiddleName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','PatientLastName','PatientName_LastName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','UserDefined2','PatientAccountNumber');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ProviderName','PharmacyName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ProviderAddress1','PharmacyAddress_Street1'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ProviderAddress2','PharmacyAddress_Street2'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ProviderCity','PharmacyAddress_City'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ProviderState','PharmacyAddress_State'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ProviderZip','PharmacyAddress_Zip'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ProviderId','PharmacyTIN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ServiceTypeCode','ClaimType'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','InNetwork','NetworkStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ClaimRecordNum','ClaimExternalLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ServiceFrom','ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','Notes','Remarks');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','AdjClaimNumber','OrigSourceId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','TypeOfService','LineType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','AdjustmentType','AdjustmentType');             
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','AmtCharged','BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','AmtPaid','PlanPaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','Deductible','AppliedToDeductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','Coins','CoInsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','TotalPatientLiability','PatientResponsibilityAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','AmtAllowed','EligibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthPharmaClaim','UserDefined1','AfterDiscountAmount');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CollHlth_Pharma_ClaimIns', 'HSABank_CollHlth_Pharma_ClaimIns', 'CollHlth', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CollHlth_Pharma_ClaimIns','HSABank_CollHlth_Pharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_Pharma_ClaimIns', 'HSABank_CollHlth_Pharma_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\CollHlth', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_RX_CollectiveHealth_349332_HSAB_Claims_*.txt', null, 'HSAB', 'CollHlth', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_CollHlth_Pharma_ClaimIns', 'HSABank_CollHlth_Pharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CollectiveHealthPharmaClaimRecord_schema.xml', 'HSAB', 'CollHlth', 'CollectiveHealthPharmaClaim', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_Pharma_ClaimIns', 'HSABank_CollHlth_Pharma_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_RX_CollectiveHealth_349332_HSAB_Claims_*.txt', null, 'HSAB', 'CollHlth', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CollHlth_Pharma_ClaimIns','HSABank_CollHlth_Pharma_ClaimIns','Y','Y');