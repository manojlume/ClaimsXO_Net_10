

insert into CXCMapMaster (MapId, TableName, MapType) Values('GDIFacetsCtCareMedicalClaim','Claim','GDIFacetsCtCareMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','AmtAllowed','TP_ALLOW');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','AmtPaid','TP_PAY');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','CoIns','AMT_COINS'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','ClaimNumber','SERV_NUMBER'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','Copay','AMT_COPAY'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','Deductible','AMT_DEDUCT'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','Location','LOCATION_CODE'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','PatientId','MEMBER_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','ReimbursementDate','YMDPAID'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','ServiceFrom','YMDEFF'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','ServiceType','RECORD_TYPE'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','UserDefined1','CLAIM_TYPE'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','UserDefined3','STATUS'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCareMedicalClaim','UserDefined2','PRESCRIPTION_NBR');


insert into CXCMapMaster (MapId, TableName, MapType) Values('GDIFacetsCtCarePharmaClaim','Claim','GDIFacetsCtCarePharmaClaim');

 
 
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCarePharmaClaim','ClaimNumber','ESI_ADJUD_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCarePharmaClaim','Copay','COPAY_COINS_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCarePharmaClaim','Deductible','DEDUCT_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCarePharmaClaim','PatientId','MEMBER_NUMBER'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCarePharmaClaim','ServiceFrom','DT_FILLED');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCarePharmaClaim','ServiceType','RECORD_TYPE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDIFacetsCtCarePharmaClaim','UserDefined2','PRESCRIPTION_NBR');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIFacetsCtCare_ClaimIns', 'GDIFacetsCtCare_ClaimIns', 'CtCare', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIFacetsCtCare_ClaimIns','GDIFacetsCtCare_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIFacetsCtCare_ClaimIns', 'GDIFacetsCtCare_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\CtCare\Facets', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CCI_GDI_CCOMM_HRATPA_EDL_XW01_SIT_TEST_*.txt', null, 'GDI', 'CtCare', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType])  
VALUES ('GDIFacetsCtCare_ClaimIns', 'GDIFacetsCtCare_ClaimIns', 'INSERT_FACETS_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,NULL, 'GDI', 'CtCare', 'GDIFacetsCtCare');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIFacetsCtCare_ClaimIns', 'GDIFacetsCtCare_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CCI_GDI_CCOMM_HRATPA_EDL_XW01_SIT_TEST_*.txt', null, 'GDI', 'CtCare', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIFacetsCtCare_ClaimIns','GDIFacetsCtCare_ClaimIns','Y','Y');
