-- UHC CDD Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('UHCCDDMedicalClaim','Claim','UHCCDDMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','AdjustmentType','OMD_AdjType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ClaimNumber','OMD_ICN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ClaimRecordNum','OMD_LineNbr');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','CoIns','OMD_CoIns');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','Copay','OMD_Copay');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','Deductible','OMD_Ded');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','InNetwork','OMD_Network');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','Location','OMD_POS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientFirstName','OMD_FName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientId','OMD_PatientNbr');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientDOB','OMD_DOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PatientLastName','OMD_LName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','PayorId','OMD_EESSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProcedureCode','OMD_Filler10');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderAddress1','OMD_PayAddr');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderAddress2','OMD_Filler1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderCity','OMD_PayCt');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderId','OMD_PayId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderName','OMD_ProvName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderState','OMD_PayState');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ProviderZip','OMD_PayZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ReimbursementDate','OMD_DatePROC');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ServiceFrom','OMD_FST_DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ServiceTo','OMD_LST_DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','ServiceTypeCode','OMD_ServiceCD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','UserDefined1','OMD_Trans');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','UserDefined3','OMD_Payprov');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCCDDMedicalClaim','UserDefined8','OMD_PatResp');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIUHCCDDMedical_ClaimIns', 'GDIUHCCDDMedical_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIUHCCDDMedical_ClaimIns','GDIUHCCDDMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUHCCDDMedical_ClaimIns', 'GDIUHCCDDMedical_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\UHC', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_*_559_*.txt', null, 'GDI', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDIUHCCDDMedical_ClaimIns', 'GDIUHCCDDMedical_ClaimIns', 'INSERT_MEDICAL_CDD_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHC_CDD_Medical_schema.xml', 'GDI', 'UHC', 'UHCCDDMedicalClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUHCCDDMedical_ClaimIns', 'GDIUHCCDDMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'CDD_*_*_559_*.txt', null, 'GDI', 'UHC', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIUHCCDDMedical_ClaimIns','GDIUHCCDDMedical_ClaimIns','Y','Y');