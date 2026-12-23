
--CollectiveHealth Claim Insert
 
--CollectiveHealth Claim Record
insert into CXCMapMaster (MapId, TableName, MapType) Values('CollectiveHealthClaim','Claim','CollectiveHealthClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ClaimNumber','ClaimExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientId','DependentExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','SubscriberId','InsuredExternalObjectId');   
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PayorId','InsuredSSN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientFirstName','PatientName_FirstName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientMiddleName','PatientName_MiddleName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientLastName','PatientName_LastName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientDOB','PatientBirthDate'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','UserDefined2','PatientAccountNumber'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderId','PayToIdentifier'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderName','PayToName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderAddress1','PayToAddress_Street1'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderAddress2','PayToAddress_Street2'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderCity','PayToAddress_City'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderState','PayToAddress_State'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderZip','PayToAddress_Zip'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderNum','ProviderIdentifier'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Provider','ProviderTIN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProviderLastName','ProviderName1'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ServiceTypeCode','ClaimType'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','InNetwork','NetworkStatus');


--CollectiveHealth Claim Line Record
insert into CXCMapMaster (MapId, TableName, MapType) Values('CollectiveHealthClaimLine','Claim','CollectiveHealthClaimLine');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','ClaimNumber','ClaimExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','ClaimRecordNum','ClaimExternalLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','ServiceFrom','ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','AdjClaimNumber','OrigSourceId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','TypeOfService','LineType');            
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','AdjustmentType','AdjustmentType');             
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','ProcedureCode','ProcedureData_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','AmtCharged','BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','AmtPaid','PlanPaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','Deductible','AppliedToDeductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','Coins','CoInsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','TotalPatientLiability','PatientResponsibilityAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','AmtAllowed','EligibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaimLine','UserDefined1','AfterDiscountAmount'); 



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'CollHlth', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CollHlth_ClaimIns','HSABank_CollHlth_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\CollHlth', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HSABank_CollHlth_Claim_*.psv', null, 'HSAB', 'CollHlth', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CollectiveHealthClaimRecord_schema.xml', 'HSAB', 'CollHlth', 'CollectiveHealthClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HSABank_CollHlth_Claim_*.psv', null, 'HSAB', 'CollHlth', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CollHlth_ClaimIns','HSABank_CollHlth_ClaimIns','Y','Y');

