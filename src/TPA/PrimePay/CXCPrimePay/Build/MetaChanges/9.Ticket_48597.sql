


insert into CXCMapMaster (MapId, TableName, MapType) Values('PrimePayFacetsCtCareMedicalClaim','Claim','PrimePayFacetsCtCareMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','AmtAllowed','TP_ALLOW');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','AmtPaid','TP_PAY');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','CoIns','AMT_COINS'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','ClaimNumber','SERV_NUMBER'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','Copay','AMT_COPAY'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','Deductible','AMT_DEDUCT'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','Location','LOCATION_CODE'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','PatientId','MEMBER_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','ReimbursementDate','YMDPAID'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','ServiceFrom','YMDEFF'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','ServiceType','RECORD_TYPE'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','UserDefined1','CLAIM_TYPE'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','UserDefined3','STATUS'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCareMedicalClaim','UserDefined2','PRESCRIPTION_NBR');




insert into CXCMapMaster (MapId, TableName, MapType) Values('PrimePayFacetsCtCarePharmaClaim','Claim','PrimePayFacetsCtCarePharmaClaim'); 
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCarePharmaClaim','ClaimNumber','ESI_ADJUD_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCarePharmaClaim','Copay','COPAY_COINS_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCarePharmaClaim','Deductible','DEDUCT_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCarePharmaClaim','PatientId','MEMBER_NUMBER'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCarePharmaClaim','ServiceFrom','DT_FILLED');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCarePharmaClaim','ServiceType','RECORD_TYPE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PrimePayFacetsCtCarePharmaClaim','UserDefined2','PRESCRIPTION_NBR');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PrimePayFacetsCtCare_ClaimIns', 'PrimePayFacetsCtCare_ClaimIns', 'CtCare', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PrimePayFacetsCtCare_ClaimIns','PrimePayFacetsCtCare_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePayFacetsCtCare_ClaimIns', 'PrimePayFacetsCtCare_ClaimIns', 'PULL', 1, 'ftp\PrimePay\tocxc\claims\CtCare\Facets', 'staging\PrimePay\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CCI_PRIMEPAY_CCOMM_HRATPA_*.txt', null, 'PrimePay', 'CtCare', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePayFacetsCtCare_ClaimIns', 'PrimePayFacetsCtCare_ClaimIns', 'INSERT_FACETS_CLAIM', 2, 'staging\PrimePay\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,NULL, 'PrimePay', 'CtCare', 'PrimePayFacetsCtCare');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PrimePayFacetsCtCare_ClaimIns', 'PrimePayFacetsCtCare_ClaimIns', 'CLAIMARCH', 3, 'staging\PrimePay\in\claims', 'archive\PrimePay\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CCI_PRIMEPAY_CCOMM_HRATPA_*.txt', null, 'PrimePay', 'CtCare', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PrimePayFacetsCtCare_ClaimIns','PrimePayFacetsCtCare_ClaimIns','Y','Y');