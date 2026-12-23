--CollectiveHealth Dental

insert into CXCMapMaster (MapId, TableName, MapType) Values('CollectiveHealthDentalClaim','Claim','CollectiveHealthDentalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ClaimNumber','ClaimExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','PatientId','DependentExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','SubscriberId','InsuredExternalObjectId');   
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','PayorId','InsuredSSN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','PatientFirstName','PatientName_FirstName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','PatientMiddleName','PatientName_MiddleName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','PatientLastName','PatientName_LastName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','UserDefined2','PatientAccountNumber'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderId','PayToIdentifier'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderName','PayToName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderAddress1','PayToAddress_Street1'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderAddress2','PayToAddress_Street2'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderCity','PayToAddress_City'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderState','PayToAddress_State'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderZip','PayToAddress_Zip'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProviderNum','ProviderIdentifier'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','Provider','ProviderTIN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','RenderingProviderLastName','RenderingProviderName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ServiceTypeCode','ClaimType'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','InNetwork','NetworkStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ClaimRecordNum','ClaimExternalLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ServiceFrom','ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','Notes','Remarks');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','AdjClaimNumber','OrigSourceId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','TypeOfService','LineType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','AdjustmentType','AdjustmentType');             
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','ProcedureCode','ProcedureData_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','AmtCharged','BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','AmtPaid','PlanPaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','Deductible','AppliedToDeductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','Coins','CoInsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','TotalPatientLiability','PatientResponsibilityAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','AmtAllowed','EligibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthDentalClaim','UserDefined1','AfterDiscountAmount');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CollHlth_Dental_ClaimIns', 'HSABank_CollHlth_Dental_ClaimIns', 'CollHlth', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CollHlth_Dental_ClaimIns','HSABank_CollHlth_Dental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_Dental_ClaimIns', 'HSABank_CollHlth_Dental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\CollHlth', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_DEN_CollectiveHealth_349332_HSAB_Claims_*.txt', null, 'HSAB', 'CollHlth', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_CollHlth_Dental_ClaimIns', 'HSABank_CollHlth_Dental_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CollectiveHealthClaimRecord_schema.xml', 'HSAB', 'CollHlth', 'CollectiveHealthDentalClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_Dental_ClaimIns', 'HSABank_CollHlth_Dental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_DEN_CollectiveHealth_349332_HSAB_Claims_*.txt', null, 'HSAB', 'CollHlth', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CollHlth_Dental_ClaimIns','HSABank_CollHlth_Dental_ClaimIns','Y','Y');