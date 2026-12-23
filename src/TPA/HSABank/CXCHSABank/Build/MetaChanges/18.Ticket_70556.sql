--Kaiser medical claim insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('KaiserClaim','Claim','KaiserClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','ReimbursementType','ActionCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','UserDefined1','Status');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','PatientFirstName','RecipientName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','SubscriberId','LH1ParticipantUniqueId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','UserDefined4','ParticipantExternalId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','UserDefined2','ParticipantEmployeeNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','EmployeeFirstName','FirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','EmployeeMiddleName','MiddleName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','EmployeeLastName','LastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','PayorId','SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','ClaimNumber','ExternalClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','TotalPatientLiability','ClaimAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','AdjClaimNumber','OriginalClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','ReimbursementDate','PaidDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','ServiceFrom','ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','Deductible','DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','CoIns','CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','ProviderNum','ProviderAccountNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','Provider','ProviderID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','ProviderId','RemitProviderTIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','AmtPaid','PaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','AmtCharged','TotalAmountBilled');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','UserDefined3','ProviderDiscount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','AmtAllowed','AllowedAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','PatientDOB','PatientDOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','ServiceTypeCode','Expense');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('KaiserClaim','PlanId','PlanType');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Kaiser_ClaimIns', 'HSABank_Kaiser_ClaimIns', 'KP', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Kaiser_ClaimIns','HSABank_Kaiser_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Kaiser_ClaimIns', 'HSABank_Kaiser_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\KP', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Kaiser_374512_HSAB_Claims_*.txt', null, 'HSAB', 'KP', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Kaiser_ClaimIns', 'HSABank_Kaiser_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Kaiser_Medical_schema.xml', 'HSAB', 'KP', 'KaiserClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Kaiser_ClaimIns', 'HSABank_Kaiser_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Kaiser_374512_HSAB_Claims_*.txt', null, 'HSAB', 'KP', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Kaiser_ClaimIns','HSABank_Kaiser_ClaimIns','Y','Y');