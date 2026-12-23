
insert into CXCMapMaster (MapId, TableName, MapType) Values('OxfordClaim','Claim','OxfordClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ClaimNumber','CLAIM_NUMBER');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ClaimRecordNum','SERVICE_LINE_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','CoIns','COINSURANCE_AMOUNT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','Copay','COPAY_AMOUNT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','Deductible','DEDUCTIBLE_AMOUNT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','DependencyCode','RELATIONSHIP_TO_SUBS_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','EIN','EXTERNAL_ACCOUNT_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','EmployeeFirstName','EMPLOYEE_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','EmployeeLastName','EMPLOYEE_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','PatientFirstName','MEMBER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','PatientLastName','MEMBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','PatientSSN','MEMBER_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','PayorId','EMPLOYEE_SSN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderAddress1','PROVIDER_ADDRESS1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderAddress2','PROVIDER_ADDRESS2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderCity','PROVIDER_CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderName','PROVIDER_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderFirstName','PROVIDER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderId','PROVIDER_TAX_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderLastName','PROVIDER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderState','PROVIDER_STATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProviderZip','PROVIDER_ZIP');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ServiceFrom','SERVICE_BEGIN_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ServiceTo','SERVICE_END_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ServiceType','CHANNEL');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('OxfordClaim','ProcedureCode','PROCEDURE_CODE');


 INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PrimePayOxford_ClaimIns', 'PrimePayOxford_ClaimIns', 'Oxford', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PrimePayOxford_ClaimIns','PrimePayOxford_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePayOxford_ClaimIns', 'PrimePayOxford_ClaimIns', 'PULL', 1, 'ftp\PrimePay\tocxc\claims\Oxford', 'staging\PrimePay\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Oxford_PrimePay_*.csv', null, 'PrimePay', 'Oxford', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePayOxford_ClaimIns', 'PrimePayOxford_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PrimePay\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Oxford_schema.xml', 'PrimePay', 'Oxford', 'OxfordClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePayOxford_ClaimIns', 'PrimePayOxford_ClaimIns', 'CLAIMARCH', 3, 'staging\PrimePay\in\claims', 'archive\PrimePay\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Oxford_PrimePay_*.csv', null, 'PrimePay', 'Oxford', null);
 
Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PrimePayOxford_ClaimIns','PrimePayOxford_ClaimIns','Y','Y');





--Claim Post Agg
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PrimePay_ClaimPostAgg', 'PrimePay_ClaimPostAgg', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PrimePay_ClaimPostAgg','PrimePay_ClaimPostAgg',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePay_ClaimPostAgg', 'PrimePay_ClaimPostAgg', 'APPLY_PROVIDER_DISCOUNT', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PrimePay', null, null);
 
Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PrimePay_ClaimPostAgg','PrimePay_ClaimPostAgg','Y','Y');


--Meta Data for discounted copay
 INSERT [dbo].[DiscountedCopay] ([TPAId], [CarrierId], [EIN], [Channel], [Providers], [Copay], [DiscountedCopay], [FlagNonDiscountedProviders], [FlagNonDiscountedCopay]) VALUES (N'PrimePay', N'Oxford', N'VA3570', N'H',null , 60.0000, 45.0000, 0, 0)
 INSERT [dbo].[DiscountedCopay] ([TPAId], [CarrierId], [EIN], [Channel], [Providers], [Copay], [DiscountedCopay], [FlagNonDiscountedProviders], [FlagNonDiscountedCopay]) VALUES (N'PrimePay', N'Oxford', N'VA3570', N'H',null , 75.0000, 55.0000, 0, 0)
 INSERT [dbo].[DiscountedCopay] ([TPAId], [CarrierId], [EIN], [Channel], [Providers], [Copay], [DiscountedCopay], [FlagNonDiscountedProviders], [FlagNonDiscountedCopay]) VALUES (N'PrimePay', N'Oxford', N'VA3570', N'H',null , 80.0000, 55.0000, 0, 0)
 INSERT [dbo].[DiscountedCopay] ([TPAId], [CarrierId], [EIN], [Channel], [Providers], [Copay], [DiscountedCopay], [FlagNonDiscountedProviders], [FlagNonDiscountedCopay]) VALUES (N'PrimePay', N'Oxford', N'VA3570', N'H',null , 500.0000,300.0000, 0, 0)