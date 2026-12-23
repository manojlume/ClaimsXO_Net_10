--GDI Health New England (HNE) Meta data

insert into CXCMapMaster (MapId, TableName, MapType) Values('HealthNewEngland','Claim','HealthNewEngland');

 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','AdjustmentType','ADJUSTMENT_IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','AmtCharged','AMT_CHARGED');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','AmtPaid','AMT_PAID_BY_HNE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','CoIns','AMT_COINSURANCE'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','Copay','AMT_COPAY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','Deductible','AMT_DEDUCTIBLE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','DependencyCode','RELATIONSHIP_TO_CONTRACT_HOLDER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','Location','LOCATION');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','EmployeeFirstName','SUBSCRIBER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','EmployeeMiddleName','SUBSCRIBER_MIDDLE_INITIAL');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','EmployeeLastName','SUBSCRIBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','InNetwork','NETWORK_IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','PatientFirstName','PATIENT_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','PatientId','PATIENT_HNE_MEMBER_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','PatientLastName','PATIENT_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','PatientMiddleName','PATIENT_MIDDLE_INITIAL');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','PatientSuffix','PATIENT_SUFFIX');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','PlanId','PRODUCT_TYPE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderAddress1','PROVIDER_ADDRESS1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderAddress2','PROVIDER_ADDRESS2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderCity','PROVIDER_CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderId','PROVIDER_TIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderName','PROVIDER_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderNum','PROVIDER_NPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderState','PROVIDER_STATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ProviderZip','PROVIDER_ZIP');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ReimbursementDate','CLAIM_PAID_DT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ServiceFrom','SERVICE_START_DT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ServiceTo','SERVICE_END_DT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ServiceType','CLAIM_TYPE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','ServiceTypeCode','CLAIM_SUBTYPE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','SubscriberId','SUBSCRIBER_HNE_MEMBER_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','UserDefined1','HNE_CLAIM_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','UserDefined2','HNE_SERVICE_LINE_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','IsSensitive','PRIVACY_IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HealthNewEngland','UserDefined4','PATIENT_ACCOUNT_NBR');

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HNE_ClaimIns', 'HNE_ClaimIns', 'HNE', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HNE_ClaimIns','HNE_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HNE_ClaimIns', 'HNE_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\HNE', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDI_HNE_CLAIM_T_*.txt', null, 'GDI', 'HNE', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType])  
VALUES ('HNE_ClaimIns', 'HNE_ClaimIns', 'INSERT_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HealthNewEngland_schema.xml', 'GDI', 'HNE', 'HealthNewEngland');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HNE_ClaimIns', 'HNE_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDI_HNE_CLAIM_T_*.txt', null, 'GDI', 'HNE', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HNE_ClaimIns','HNE_ClaimIns','Y','Y');
