--HSABank OptIn/Eligibility Filter Insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HSABankEligibilityFilter','Eligibility','HSABankEligibilityFilter');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','TargetSystem','AdminAlias');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','EmployerCode','EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','SubscriberFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','SubscriberLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','SubscriberSSN','EmployeeSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','PlanPeriod','PlanYearName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','PlanName','PlanName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','BenefitEffectiveDate' ,'CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','RunOutDate','RunoutEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','Account','EmployerCode1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','GroupId','ClaimsProcessingGroupID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSABankEligibilityFilter','PlanEndDate','PlanYearEndDate');
 


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'HSAB', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'PULL', 1, N'ftp\HSAB\tocxc\xofilter', N'staging\HSAB\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HSAB_202162_STDELIG_*.csv', null, 'HSAB', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'HSAB', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\HSAB\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'EligibilityFilter_schema.xml', 'HSAB', null, 'HSABankEligibilityFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'ARCHIVE', 4, N'staging\HSAB\in\xofilter', N'archive\HSAB\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HSAB_202162_STDELIG_*.csv', null, 'HSAB', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_EligibilityFilterIns', N'HSABank_EligibilityFilterIns', N'Y', N'Y');




-- repare to Reprocess claims
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Prepare_ClaimReProc', 'HSABank_Prepare_ClaimReProc', 'PrimePay', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Prepare_ClaimReProc','HSABank_Prepare_ClaimReProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Prepare_ClaimReProc', 'HSABank_Prepare_ClaimReProc', 'PREPARE_TO_REPROCESS_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HSAB', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Prepare_ClaimReProc','HSABank_Prepare_ClaimReProc','Y','Y');




--Claims Processing (Validations)
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_ClaimProc', 'HSABank_ClaimProc', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_ClaimProc','HSABank_ClaimProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_ClaimProc', 'HSABank_ClaimProc', 'VALIDATE_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HSAB', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_ClaimProc', 'HSABank_ClaimProc', 'UPDATE_POSTVALIDATE_CLAIM', 2, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HSAB', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_ClaimProc','HSABank_ClaimProc','Y','Y');




-- Wex Claims Import Gen
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_WexImport_ClaimGen','HSABank_WexImport_ClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'GEN_LH1_CLAIM', 1, null, 'staging\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'HSAB', null, null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'Push_Claim', 2, 'staging\HSAB\out\claims', 'ftp\HSAB\fromcxc\WEX', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null,'HSAB', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_ClaimGen', 'HSABank_WexImport_ClaimGen', 'CLAIMARCH', 3, 'staging\HSAB\out\claims', 'archive\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null, 'HSAB', null, null, null);



Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_WexImport_ClaimGen','HSABank_WexImport_ClaimGen','Y','Y');







-- Wex Claims Import Gen for Reprocess
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_WexImport_RClaimGen','HSABank_WexImport_RClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 1, null, 'staging\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'HSAB', null, null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'Push_Claim', 2, 'staging\HSAB\out\claims', 'ftp\HSAB\fromcxc\WEX', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null,'HSAB', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HSABank_WexImport_RClaimGen', 'HSABank_WexImport_RClaimGen', 'CLAIMARCH', 3, 'staging\HSAB\out\claims', 'archive\HSAB\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*_HSAB_Claims_*.xml', null, 'HSAB', null, null, null);



Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_WexImport_RClaimGen','HSABank_WexImport_RClaimGen','Y','Y');


--- Generate HSAB Trigger file 
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('HSABTriggerFileGen', 'Eligibility', 'HSABTriggerFileGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','SubscriberSSN','FSAXSSN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','Account','FSAXGroupNumber');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','SubscriberLastName','FSAXLastName');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','SubscriberFirstName','FSAXFirstName');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HSAB_TriggeFile_Gen', 'HSAB_TriggeFile_Gen', 'GEN_TRIGGER_FILE', 1, NULL, 'staging\HSAB\out\xofilter', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TriggerFile_Schema.xml', 'HSAB', NULL, 'HSABTriggerFileGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HSAB_TriggeFile_Gen', 'HSAB_TriggeFile_Gen', 'PUSH', 2, 'staging\HSAB\out\xofilter', 'ftp\HSAB\fromcxc\xofilter', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HCSC-BCBSIL-FSA-Eligibility-File_*.txt',NULL, 'HSAB', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HSAB_TriggeFile_Gen', 'HSAB_TriggeFile_Gen', 'ARCHIVE', 3, 'staging\HSAB\out\xofilter', 'archive\HSAB\out\xofilter', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HCSC-BCBSIL-FSA-Eligibility-File_*.txt',NULL, 'HSAB', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('HSAB_TriggeFile_Gen','HSAB_TriggeFile_Gen','Y','Y');

--MetaData for Metric update

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', N'CXC', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'HSAB', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_MetricUpdate', N'HSABank_MetricUpdate', N'Y', N'Y');





-- Audit Report
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', N'CXCAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HSAB', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_Audit', N'HSABank_Audit', N'Y', N'Y')




-- Audit Report for Reprocess
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', N'CXCAUDIT_REPROCESS', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HSAB', null, null, null);


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSABank_RAudit', N'HSABank_RAudit', N'Y', N'Y')




-- Alert for missing feeds
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'prod_%_decare_303879_hsab_claims_%.txt', null, 'HSAB', 'AnthemDecare', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_CareFirst_589312_HSAB_Claims_%.txt', null, 'HSAB', 'CareFirst', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_DeltaDentalOfMI_591831_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalMI', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_DDMN_407526_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalMN', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_DDVA_209261_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalVA', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_Kaiser_374512_HSAB_Claims_%.txt', null, 'HSAB', 'KP', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_Medica_884758_HSAB_Claims_%.txt', null, 'HSAB', 'Medica', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_UHC_102266_HSAB_Claims_%.txt', null, 'HSAB', 'UHC', 'H', null)
--Note: For VSP feeds are once in a month feeds and they do not come on a specific date. So we cannot monitor VSP feeds today.
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_%_EyeMed_895452_HSAB_Claims_%.csv', null, 'HSAB', 'EYEMED', null, 3)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_Luminare_463015_HSAB_Claims_%.txt', null, 'HSAB', 'LUMINARE', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_%_MODAHealth_886435_HSAB_Claims_%.csv', null, 'HSAB', 'MODAHEALTH', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_%_Ameritas_275323_HSAB_Claims_%.txt', null, 'HSAB', 'Ameritas', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_GMR537_DDInsCo_201670_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDental', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_RMF445_DDInsCo_201670_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDental', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (0, 'PROD_TRE310%_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_CCS618_DeltaDentalCA_113955_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalCA', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_SAP041_DeltaDentalCA_113955_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalCA', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_ICR156_CIGNA_538332_HSAB_Claims_%.txt', null, 'HSAB', 'Cigna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_ICR156_CIGNA_538332_HSAB_DEN_Claims_%.txt', null, 'HSAB', 'Cigna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_BCBSMN_437847_HSAB_Claims_%.txt', null, 'HSAB', 'BCBSMN', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_BCBSKC_403294_HSAB_Claims_%.txt', null, 'HSAB', 'BCBSKC', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_NationalAlliance_904533_HSAB_Claims_%.txt', null, 'HSAB', 'BCBSSC', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_DDKS_521306_HSAB_DEN_Claims_%.txt', null, 'HSAB', 'DeltaDentalKS', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_Anthem_699086_HSAB_Claims_%.txt', null, 'HSAB', 'Anthem', 'V', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_CAC888_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_JWS032_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_NCH441_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_PTL618_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_SAP041_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth) values (null, 'PROD_BCBSRI_562099_HSAB_Claims_%.txt', null, 'HSAB', 'BCBSRI', null, null)




INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSAB_AlertGen', N'HSAB_AlertGen', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSAB_AlertGen', N'HSAB_AlertGen', N'Y', N'Y')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'HSAB_AlertGen', N'HSAB_AlertGen', N'MISSING_CLAIM_FEED', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HSAB', null, null, null)




--Aetna Weekly Medical Dental Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('AetnaWeeklyMedicalDentalClaim','Claim','AetnaWeeklyMedicalDentalClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AdjClaimNumber','OriginalClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AdjustmentType','AdjustmentIndicator');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AmtAllowed','CoveredAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AmtCharged','GrossBilledAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AmtPaid','TotalPaidAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ClaimNumber','SourceClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ClaimRecordNum','ExpenseLineNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','DependencyCode','MembersRelationshiptoEmployee');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','EmployeeFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','EmployeeLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','GroupId','HierarchyLevel3');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','Location','PlaceofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','Coins','CoinsuranceAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','Copay','CopayAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','Deductible','DeductibleAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientFirstName','PatientFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientLastName','PatientLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientId','PatientAccountNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientDOB','MembersDOB');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PayorId','EmployeesSSNNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProcedureCode','CPT4ProcedureCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderAddress1', 'PaytoProviderAddress');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderAddress2', 'PaytoProviderAddress2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderCity', 'PaytoProviderCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderId', 'ServicingProviderTIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderName','BillingProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderNum','ServicingProviderNPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderState','PaytoProviderState');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderZip','PaytoProviderZip');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ReimbursementDate','DateProcessed');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','RenderingProviderFirstName','ServicingProviderFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','RenderingProviderLastName','ServicingProviderLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ServiceFrom', 'DateServiceStarted');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ServiceTo', 'DateServiceStopped');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','SubscriberId', 'NonEESSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','TotalPatientLiability','FSAEligibleMemberOOPAmt');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined1', 'ClaimCategory');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined2','ServicingProviderPIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined3','ServicingProviderType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined4','BenefitIdentificationCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined5','HierarchyLevel5');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined8','HierarchyLevel6');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined9','FSAEligibleNotCoveredAmount');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'Aetna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns','HSABank_AetnaWeekly_Medical_Dental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Aetna', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Aetna_263842_HSAB_Claims_*.txt', null, 'HSAB', 'Aetna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AetnaWeekly_Medical_Dental_schema.xml', 'HSAB', 'Aetna', 'AetnaWeeklyMedicalDentalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Aetna_263842_HSAB_Claims_*.txt', null, 'HSAB', 'Aetna', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns','HSABank_AetnaWeekly_Medical_Dental_ClaimIns','Y','Y');


--Ameritas Dental Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('AmeritasDentalClaim','Claim','AmeritasClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','AmtAllowed','ALLOWEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','AmtCharged','BILLEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','AmtPaid','PAIDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ClaimNumber','CLAIMNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','CoIns','COINSURANCE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','Deductible','DEDUCTIBLE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','DependencyCode','PATIENTRELATION');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','DisallowedReasonCode','REASONDENIED');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','EmployeeFirstName','EMPLOYEEFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','EmployeeLastName','EMPLOYEELASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','OtherPR','EXCLUDEDBYMAXIMUM');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientFirstName','PATIENTFIRSTNAME'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientDOB','PATIENTDATEOFBIRTH');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientGender','PATIENTGENDER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PatientLastName','PATIENTLASTNAME'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PayorId','EMPLOYEESSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','PlanId','POLICYNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ProcedureCode','ADAPROCEDURECODE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ProviderId','PROVIDERTAXID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ProviderName','PROVIDERNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','ServiceFrom', 'DATEOFSERVICE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','UserDefined2', 'DENIEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','TotalPatientLiability', 'PATIENTRESPONSIBILITY');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'Ameritas', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Ameritas_Dental_ClaimIns','HSABank_Ameritas_Dental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Ameritas', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Ameritas_275323_HSAB_Claims_*.txt', null, 'HSAB', 'Ameritas', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Ameritas_Dental_schema.xml', 'HSAB', 'Ameritas', 'AmeritasClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Ameritas_Dental_ClaimIns', 'HSABank_Ameritas_Dental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Ameritas_275323_HSAB_Claims_*.txt', null, 'HSAB', 'Ameritas', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Ameritas_Dental_ClaimIns','HSABank_Ameritas_Dental_ClaimIns','Y','Y');



--Anthem Decare Dental Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('AnthemDecareDentalClaim','Claim','AnthemDecareClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','AdjustmentType','Claim_Generation');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','AmtCharged','Charged_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ClaimNumber','Claim_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ClaimRecordNum','Procedure_Line_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','CoIns','Coinsurance_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','Deductible','Deductible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','EmployeeFirstName','Subscriber_First_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','EmployeeLastName','Subscriber_Last_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','GroupId','Group_Number'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PatientFirstName','Patient_First_Name'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PatientDOB','Patient_Date_Of_Birth'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PatientLastName','Patient_Last_Name'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','PayorId','Subscriber_Primary_Id'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ProcedureCode','Procedure_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ReimbursementDate','Claim_Adjudication_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','ServiceFrom', 'Date_Of_Service');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','SubscriberId', 'Subscriber_Alternate_Id');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','TotalPatientLiability', 'Patient_Responsibility_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AnthemDecareDentalClaim','UserDefined1', 'Processing_Policy');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'AnthemDecare', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_AnthemDecare_Dental_ClaimIns','HSABank_AnthemDecare_Dental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\AnthemDecare', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Decare_303879_HSAB_Claims_*.txt', null, 'HSAB', 'AnthemDecare', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AnthemDecare_Dental_schema.xml', 'HSAB', 'AnthemDecare', 'AnthemDecareClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AnthemDecare_Dental_ClaimIns', 'HSABank_AnthemDecare_Dental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Decare_303879_HSAB_Claims_*.txt', null, 'HSAB', 'AnthemDecare', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_AnthemDecare_Dental_ClaimIns','HSABank_AnthemDecare_Dental_ClaimIns','Y','Y');



--Anthem Vision Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_AnthemVisionClaim','Claim','HSAB_AnthemVisionClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','AdjustmentType','AdjustmentIndicator');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','ClaimNumber','ClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','ClaimRecordNum','ClaimLineNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','DependencyCode','PatientRelationship');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','EmployeeFirstName','SubscriberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','EmployeeMiddleName','SubscriberMiddleInitial');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','EmployeeLastName','SubscriberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','GroupId','WDSGroupNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PatientFirstName','PatientFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PatientLastName','PatientLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PatientMiddleName','PatientMiddleInitial');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_AnthemVisionClaim','ProcedureCode','ProcedureCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_AnthemVisionClaim','ProviderName','ProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','ServiceFrom', 'DateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','ServiceTypeCode', 'ClaimType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','SubscriberId', 'SubscriberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_AnthemVisionClaim','TotalPatientLiability','PatientOwesAmount');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'Anthem', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Anthem_Vision_ClaimIns','HSABank_Anthem_Vision_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Anthem', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Anthem_699086_HSAB_Claims_*.txt', null, 'HSAB', 'Anthem', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Anthem_Vision_schema.xml', 'HSAB', 'Anthem', 'HSAB_AnthemVisionClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Anthem_Vision_ClaimIns', 'HSABank_Anthem_Vision_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Anthem_699086_HSAB_Claims_*.txt', null, 'HSAB', 'Anthem', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Anthem_Vision_ClaimIns','HSABank_Anthem_Vision_ClaimIns','Y','Y');



-- BCBSKC Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('BCBSKCClaim', 'Claim', 'BCBSKCClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'AdjustmentType', 'Adjustment_Flag');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ClaimNumber', 'Carrier_Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'Copay', 'Patient_Responsibility_CoPay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'Coins', 'Patient_Responsibility_Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'Deductible', 'Patient_Responsibility_Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'EmployeeFirstName', 'Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'EmployeeLastName', 'Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'GroupId', 'Client_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'PatientFirstName', 'Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'PatientLastName', 'Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'PayorId', 'Participant_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderAddress1', 'Provider_Address_Line_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderAddress2', 'Provider_Address_Line_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderCity', 'Provider_Address_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderName', 'Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderState', 'Provider_Address_State_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ProviderZip', 'Provider_Address_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ReimbursementDate', 'Process_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ServiceFrom', 'Date_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSKCClaim', 'ServiceTypeCode', 'Transaction_Code');


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'BCBSKC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_BCBSKC_ClaimIns','HSABank_BCBSKC_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSKC', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSKC_403294_HSAB_Claims_*.txt', 'BCBSKC_Medical_schema.xml', 'HSAB', 'BCBSKC', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSKC_Medical_schema.xml', 'HSAB', 'BCBSKC', 'BCBSKCClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSKC_ClaimIns', 'HSABank_BCBSKC_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSKC_403294_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSKC', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_BCBSKC_ClaimIns','HSABank_BCBSKC_ClaimIns','Y','Y');



-- BCBSMN Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('BCBSMNClaim', 'Claim', 'BCBSMNClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AdjustmentType', 'ProcessStatusCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AmtAllowed', 'AllowedAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AmtCharged', 'TotalSubmittedCharges');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'AmtPaid', 'Payment');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ClaimNumber', 'ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ClaimRecordNum', 'LineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'Coins', 'CoInsuranceCoPay');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'Deductible', 'DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'EmployeeFirstName', 'ContractHolderFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'EmployeeLastName', 'ContractHolderLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'GroupId', 'GroupNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PatientFirstName', 'PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PatientDOB', 'PatientBirthDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PatientLastName', 'PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'PayorId', 'EmployeeAgreementNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderAddress1', 'BillingProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderAddress2', 'BillingProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderCity', 'BillingProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderName', 'BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderState', 'BillingProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ProviderZip', 'BillingProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'RenderingProviderLastName', 'NameOfPerformingProvider');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ServiceFrom', 'FromDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'ServiceTo', 'ThroughDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined1', 'ClientNumber'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined2', 'COBAmount'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined3', 'AdjustmentDate'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSMNClaim', 'UserDefined7', 'FinalizationDate'); 


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'BCBSMN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_BCBSMN_ClaimIns','HSABank_BCBSMN_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSMN', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSMN_437847_HSAB_Claims_*.txt', 'BCBSMN_Medical_schema.xml', 'HSAB', 'BCBSMN', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSMN_Medical_schema.xml', 'HSAB', 'BCBSMN', 'BCBSMNClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSMN_ClaimIns', 'HSABank_BCBSMN_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_BCBSMN_437847_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSMN', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_BCBSMN_ClaimIns','HSABank_BCBSMN_ClaimIns','Y','Y');



--BCBSRI medical claim insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('HSAB_BCBSRIClaim', 'Claim', 'HSAB_BCBSRIClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'AdjustmentType', 'ClaimStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'AmtCharged', 'BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ClaimNumber', 'ExternalClaimID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ClaimRecordNum', 'ExternalClaimLine');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'CoIns', 'CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'Copay', 'CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'Deductible', 'DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'DependencyCode', 'DependentRelationship');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'GroupId', 'EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PatientFirstName', 'PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PatientLastName', 'PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PatientSSN', 'DependentSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'PayorId', 'MemberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProcedureCode', 'ProcedureCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'Provider', 'PaymentProviderID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderAddress1', 'PaymentProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderAddress2', 'PaymentProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderCity', 'PaymentProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderId', 'PaymentProviderTaxID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderLastName', 'PaymentProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderName', 'ProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderState', 'PaymentProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ProviderZip', 'PaymentProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ServiceFrom', 'ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'ServiceTo', 'ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'SubscriberId', 'MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'TotalPatientLiability', 'MemberResponsibility');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined1', 'ClaimFor');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined2', 'OtherMemberResponsibilityAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined3', 'PaymentProviderAddress3');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_BCBSRIClaim', 'UserDefined4', 'ProviderEIN');

insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI)
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'BCBSRI', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSRI', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_BCBSRI_562099_HSAB_Claims_*.txt', 'BCBSRI_Medical_schema.xml', 'HSAB', 'BCBSRI', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSRI_Medical_schema.xml', 'HSAB', 'BCBSRI', 'HSAB_BCBSRIClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType])
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_BCBSRI_562099_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSRI', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
values ('HSABank_BCBSRI_ClaimIns', 'HSABank_BCBSRI_ClaimIns', 'Y', 'Y');



-- BCBSSC Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('BCBSSCClaim', 'Claim', 'BCBSSCClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'AdjustmentType', 'CLM-ADJ-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'AmtAllowed', 'HRA-ELIG-AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'AmtPaid', 'HRA-PAID-AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ClaimNumber', 'CLAIM NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ClaimRecordNum', 'LINE-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'CoIns', 'COINS-RATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'DependencyCode', 'RELATIONSHIP');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'EmployeeFirstName', 'SUBS-FNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'EmployeeLastName', 'SUBS-LNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'GroupId', 'CLI_NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'InNetwork', 'BENE_TYP');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PatientFirstName', 'PAT-FIRST-NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PatientId', 'PAT-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PatientLastName', 'PAT-LNAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'PayorId', 'SUBSCR-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderAddress1', 'PRV-ADDRESS2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderCity', 'PRV-CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderId', 'BILLING - NPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderName', 'PRV-ALPHA-NME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderNum', 'RENDERING - NPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderState', 'PRV-STATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ProviderZip', 'PRV-ZIP-CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ReimbursementDate', 'DTE-DISP');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceFrom', 'DTE-SRVC-BEG');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceTo', 'DTE-SRVC-END');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceType', 'COVR-INDC');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'ServiceTypeCode', 'RPT-TYP-OF-SRVC');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'TPAParticipantId', 'SCRAMBLED ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined1', 'ITS-CLAIM-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined2', 'PAY-TO-CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined3', 'SUB-CLM-NO');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined4', 'AMT-DEDN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined5', 'SPECL-DED');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined8', 'ALTID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('BCBSSCClaim', 'UserDefined9', 'AMMS-STAT-CD');


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'BCBSSC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_BCBSSC_ClaimIns','HSABank_BCBSSC_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\BCBSSC', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_NationalAlliance_904533_HSAB_Claims_*.txt', 'BCBSSC_Medical_schema.xml', 'HSAB', 'BCBSSC', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'BCBSSC_Medical_schema.xml', 'HSAB', 'BCBSSC', 'BCBSSCClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_BCBSSC_ClaimIns', 'HSABank_BCBSSC_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_NationalAlliance_904533_HSAB_Claims_*.txt', NULL, 'HSAB', 'BCBSSC', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_BCBSSC_ClaimIns','HSABank_BCBSSC_ClaimIns','Y','Y');



--CareFirst Medical Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('CareFirstMedicalClaim','Claim','CareFirstClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ClaimNumber','Carrier_Claim_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','Coins','CoInsurance_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','Copay','Copay_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','Deductible','Deductible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','DivisionId','Client_Id');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','PayorId','Participant_Id');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderId','Provider_NPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderName','Provider_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderAddress1','Provider_Address1'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderAddress2','Provider_Address2'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderCity','Provider_City'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderState','Provider_State'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ProviderZip','Provider_ZipCode'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ReimbursementType','Adjustment_Flag');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ReimbursementDate','Process_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ServiceFrom', 'Date_Of_Service');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','ServiceTypeCode', 'Transaction_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('CareFirstMedicalClaim','UserDefined1', 'Carrier_Id');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'CareFirst', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CareFirst_Medical_ClaimIns','HSABank_CareFirst_Medical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\CareFirst', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CareFirst_589312_HSAB_Claims_*.txt', null, 'HSAB', 'CareFirst', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CareFirst_Medical_schema.xml', 'HSAB', 'CareFirst', 'CareFirstClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CareFirst_Medical_ClaimIns', 'HSABank_CareFirst_Medical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CareFirst_589312_HSAB_Claims_*.txt', null, 'HSAB', 'CareFirst', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CareFirst_Medical_ClaimIns','HSABank_CareFirst_Medical_ClaimIns','Y','Y');


 
--CollectiveHealth

insert into CXCMapMaster (MapId, TableName, MapType) Values('CollectiveHealthClaim','Claim','CollectiveHealthClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ClaimNumber','ClaimExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientId','DependentExternalObjectId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','SubscriberId','InsuredExternalObjectId');   
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PayorId','InsuredSSN'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientFirstName','PatientName_FirstName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientMiddleName','PatientName_MiddleName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','PatientLastName','PatientName_LastName'); 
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
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','RenderingProviderLastName','RenderingProviderName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ServiceTypeCode','ClaimType'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','InNetwork','NetworkStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ClaimRecordNum','ClaimExternalLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ServiceFrom','ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Notes','Remarks');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AdjClaimNumber','OrigSourceId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','TypeOfService','LineType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AdjustmentType','AdjustmentType');             
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProcedureCode','ProcedureData_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AmtCharged','BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AmtPaid','PlanPaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Deductible','AppliedToDeductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Coins','CoInsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','TotalPatientLiability','PatientResponsibilityAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AmtAllowed','EligibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','UserDefined1','AfterDiscountAmount');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'CollHlth', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CollHlth_ClaimIns','HSABank_CollHlth_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\CollHlth', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_MED_CollectiveHealth_349332_HSAB_Claims_*.txt', null, 'HSAB', 'CollHlth', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CollectiveHealthClaimRecord_schema.xml', 'HSAB', 'CollHlth', 'CollectiveHealthClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CollHlth_ClaimIns', 'HSABank_CollHlth_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_MED_CollectiveHealth_349332_HSAB_Claims_*.txt', null, 'HSAB', 'CollHlth', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CollHlth_ClaimIns','HSABank_CollHlth_ClaimIns','Y','Y');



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


-- Cigna Medical Claim insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('CignaMedicalClaim','Claim','CignaMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ClaimRecordNum','ClaimLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','GroupId','AccountNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','PayorId','SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ProviderId','ServicingProviderTaxId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ProviderName','BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ServiceFrom','FromDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ServiceTo','ToDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ServiceTypeCode','CoverageCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','TotalPatientLiability','PatientResponsibility');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'Cigna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CignaMedical_ClaimIns','HSABank_CignaMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Cigna', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Cigna_538332_HSAB_Claims_*.txt', null, 'HSAB', 'Cigna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Cigna_Medical_schema.xml', 'HSAB', 'Cigna', 'CignaMedicalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaMedical_ClaimIns', 'HSABank_CignaMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Cigna_538332_HSAB_Claims_*.txt', null, 'HSAB', 'Cigna', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CignaMedical_ClaimIns','HSABank_CignaMedical_ClaimIns','Y','Y');



-- Cigna Dental Claim insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('CignaDentalClaim','Claim','CignaDentalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ClaimRecordNum','ClaimLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','EmployeeFirstName','SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','EmployeeLastName','SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','GroupId','AccountNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','PayorId','SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ProviderId','ServicingProviderTaxId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ProviderName','BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ServiceFrom','FromDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ServiceTo','ToDateOfService');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','ServiceTypeCode','CoverageCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaDentalClaim','TotalPatientLiability','PatientResponsibility');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'Cigna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_CignaDental_ClaimIns','HSABank_CignaDental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Cigna', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CIGNA_538332_HSAB_DEN_Claims_*.txt', null, 'HSAB', 'Cigna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Cigna_Dental_schema.xml', 'HSAB', 'Cigna', 'CignaDentalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_CignaDental_ClaimIns', 'HSABank_CignaDental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_CIGNA_538332_HSAB_DEN_Claims_*.txt', null, 'HSAB', 'Cigna', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_CignaDental_ClaimIns','HSABank_CignaDental_ClaimIns','Y','Y');

-- DeltaDental

insert into CXCMapMaster (MapId, TableName, MapType) values ('HSAB_DeltaDentalClaim', 'Claim', 'HSAB_DeltaDentalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'AdjustmentType', 'Adjustment_Flag');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'ClaimNumber', 'Carrier_Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'CoIns', 'Patient_Responsibility_CoInsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'Copay', 'Patient_Responsibility_CoPay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'Deductible', 'Patient_Responsibility_Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'GroupId', 'Client_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'PayorId', 'Participant_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'ServiceFrom', 'Date_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_DeltaDentalClaim', 'ServiceTypeCode', 'Transaction_Code');

insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'DeltaDental', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) values ('HSABank_DeltaDental_ClaimIns','HSABank_DeltaDental_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDental', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDInsCo_201670_HSAB_Claims_*.txt', 'DeltaDental_schema.xml', 'HSAB', 'DeltaDental', 'HSAB_DeltaDentalClaim');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'DeltaDental_schema.xml', 'HSAB', 'DeltaDental', 'HSAB_DeltaDentalClaim');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDental_ClaimIns', 'HSABank_DeltaDental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDInsCo_201670_HSAB_Claims_*.txt', NULL, 'HSAB', 'DeltaDental', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) values ('HSABank_DeltaDental_ClaimIns','HSABank_DeltaDental_ClaimIns','Y','Y');


-- DeltaDentalVA

insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalVAClaim','Claim','DeltaDentalVAClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AdjClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AdjustmentType','Adjudication_Flag');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AmtAllowed','Covered_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AmtCharged','Provider_Submitted_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','AmtPaid','Approved_Payment_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ClaimNumber','Original_Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','DivisionId','Client_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','GroupId','Group_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','PatientFirstName','Patient_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','PatientLastName','Patient_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','PayorId','Social_Security_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ProcedureCode','ICD9_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','RenderingProviderLastName','Rendering_Provider_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ReimbursementDate','Adjudication_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ServiceFrom','Start_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ServiceTo','End_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','ServiceTypeCode','Claim_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','SubscriberId','Employee_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','TotalPatientLiability','Payment_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','UserDefined1','Code_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','UserDefined2','Code_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalVAClaim','UserDefined3','Prime_Plan_Payment_Amount');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'DeltaDentalVA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalVA_ClaimIns','HSABank_DeltaDentalVA_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalVA', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDVA_209261_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalVA', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalVA_schema.xml', 'HSAB', 'DeltaDentalVA', 'DeltaDentalVAClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalVA_ClaimIns', 'HSABank_DeltaDentalVA_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDVA_209261_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalVA', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalVA_ClaimIns','HSABank_DeltaDentalVA_ClaimIns','Y','Y');


--DeltaDentalCA Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_DeltaDentalCAClaim','Claim','HSAB_DeltaDentalCAClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AdjClaimNumber','DELTASEQUENCENBR');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AmtAllowed','TOTALALLOWED');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AmtCharged','TOTALCHARGEAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','AmtPaid','PAIDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ClaimNumber','CLAIMNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ClaimRecordNum','ServiceLinenumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','CoIns','COINSURANCE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Copay','COPAY');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Deductible','DEDUCTIBLEAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','DependencyCode','PATIENTRELATIONSHIP');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','DivisionId','DIVISION');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','EmployeeFirstName','SUBSCRIBERFIRSTINITIAL');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','EmployeeLastName','SUBSCRIBERLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Groupid','GROUPNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','InNetwork','NETWORKINDICATOR');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientFirstName','PATIENTFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientLastName','PATIENTLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientDOB','PATIENTBIRTHDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientGender','PATIENTSGENDERCODE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PatientSSN','PatientSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','PayorId','SUBSCRIBERSSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProcedureCode','PRIMARYPROCEDURECODE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','Provider','ProviderNPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderAddress1','PROVIDERADDRESS');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderCity','PROVIDERCITY');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderFirstName','PROVIDERFIRST');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderLastName','PROVIDERLAST');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderId','PROVIDERTAXID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderNum','PROVIDERNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderState','PROVIDERSTATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ProviderZip','PROVIDERZIP');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ReimbursementDate','PAIDDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ServiceFrom','FIRSTDATEOFSERVICE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','ServiceTo','LASTDATEOFSERVICE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','TotalPatientLiability','PATIENTPAIDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined1','NUMBEROFSERVICES');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined2','DENIEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined3','LINECHARGEAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined4','ALLOWEDAMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined5','COVEREDCHARGES');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_DeltaDentalCAClaim','UserDefined8','OTHERCARRIERAMOUNT');




INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'DeltaDentalCA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalCA_ClaimIns','HSABank_DeltaDentalCA_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalCA', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalCA_113955_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalCA', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalCA_schema.xml', 'HSAB', 'DeltaDentalCA', 'HSAB_DeltaDentalCAClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalCA_ClaimIns', 'HSABank_DeltaDentalCA_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalCA_113955_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalCA', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalCA_ClaimIns','HSABank_DeltaDentalCA_ClaimIns','Y','Y');

-- DeltaDentalKS

insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalKSClaim','Claim','DeltaDentalKSClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','AdjustmentType','Is_Adjusted');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','AmtAllowed','Allowed_Claim_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','AmtCharged','Billed_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ClaimNumber','Claim_Hcc_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ClaimRecordNum','Claim_Line_Hcc_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','CoIns','Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','DependencyCode','Edi_Relationship_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientFirstName','Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientGender','Member_Gender');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientLastName','Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PatientMiddleName','Member_Middle_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','PayorId','Subscriber_Ssn_Nodash');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderAddress1','Provider_Office_Address');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderAddress2','Provider_Office_Address2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderCity','Provider_Office_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderName','Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderState','Provider_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ProviderZip','Provider_Office_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ServiceFrom','Service_Start_Date_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ServiceTypeCode','Miscellaneous1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','TotalPatientLiability','Net_Member_Resp_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','UserDefined6','First_Adjudication_Date');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'DeltaDentalKS', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalKS_ClaimIns','HSABank_DeltaDentalKS_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalKS', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDKS_521306_HSAB_*_Claims_*.txt', null, 'HSAB', 'DeltaDentalKS', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalKS_schema.xml', 'HSAB', 'DeltaDentalKS', 'DeltaDentalKSClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalKS_ClaimIns', 'HSABank_DeltaDentalKS_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDKS_521306_HSAB_*_Claims_*.txt', null, 'HSAB', 'DeltaDentalKS', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalKS_ClaimIns','HSABank_DeltaDentalKS_ClaimIns','Y','Y');


-- DeltaDentalMN

insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalMNClaim','Claim','DeltaDentalMNClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','AdjustmentType','Adjustment_Claim_Ind');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','GroupId','Group_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','PatientFirstName','Patient_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','PatientLastName','Patient_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','PayorId','Subscriber_Primary_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ProcedureCode','Procedure_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ReimbursementDate','Claim_Process_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','ServiceFrom','Date_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','SubscriberId','Subscriber_Alternate_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','TotalPatientLiability','Patient_Responsibility_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMNClaim','Coins','Coinsurance_Amount');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'DeltaDentalMN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalMN_ClaimIns','HSABank_DeltaDentalMN_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalMN', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMN_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMN', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalMN_schema.xml', 'HSAB', 'DeltaDentalMN', 'DeltaDentalMNClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMN_ClaimIns', 'HSABank_DeltaDentalMN_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMN_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMN', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalMN_ClaimIns','HSABank_DeltaDentalMN_ClaimIns','Y','Y');


-- DeltaDentalMI

insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalMIClaim','Claim','DeltaDentalMIClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','AdjustmentType','ADJUSTMENT_CLAIM_IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ClaimNumber','CLAIM_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ClaimRecordNum','SERVICE_LINE_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','DivisionId','SUBCLIENT_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','EmployeeFirstName','SUBSCRIBER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','EmployeeLastName','SUBSCRIBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','GroupId','CLIENT_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','PatientFirstName','PERSON_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','PatientLastName','PERSON_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','PayorId','SUBSCRIBER_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ProcedureCode','PROCEDURE_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ReimbursementDate','PAID_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','ServiceFrom','DOS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','TotalPatientLiability','PATIENT_PAY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalMIClaim','UserDefined1','CLAIM_TYPE');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'DeltaDentalMN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_DeltaDentalMI_ClaimIns','HSABank_DeltaDentalMI_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalMI', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalOfMI_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMI', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'DeltaDentalMI_schema.xml', 'HSAB', 'DeltaDentalMI', 'DeltaDentalMIClaim', 'D');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_DeltaDentalMI_ClaimIns', 'HSABank_DeltaDentalMI_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DeltaDentalOfMI_*_HSAB_Claims_*.txt', null, 'HSAB', 'DeltaDentalMI', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_DeltaDentalMI_ClaimIns','HSABank_DeltaDentalMI_ClaimIns','Y','Y');



-- DeltaDentalIL

insert into CXCMapMaster (MapId, TableName, MapType) values ('DeltaDentalILClaim', 'Claim', 'DeltaDentalILClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ClaimNumber', 'CLM_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ClaimRecordNum', 'LIN_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'DivisionId', 'GROUP_SUB');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'EmployeeFirstName', 'EMPLOYEE_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'EmployeeMiddleName', 'EMPLOYEE_MIDDLE_INIT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'EmployeeLastName', 'EMPLOYEE_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'GroupId', 'GROUP_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PatientFirstName', 'PATIENT_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PatientLastName', 'PATIENT_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PatientMiddleName', 'PAT_MID_INIT');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'PayorId', 'MEMBER_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProcedureCode', 'PROC_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderAddress1', 'PRVDR_ADR1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderAddress2', 'PRVDR_ADR2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderCity', 'PRVDR_CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderId', 'TAX_ID_NBR');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderName', 'PRVDR_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderState', 'PRVDR_STATE_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ProviderZip', 'PRVDR_ZIP_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ReimbursementDate', 'CHECK_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'RenderingProviderLastName', 'PAYEE_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'ServiceFrom', 'SERVICE_DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalILClaim', 'TotalPatientLiability', 'PATIENT_BALANCE');

insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'DeltaDentalIL', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_DeltaDentalIL_ClaimIns','HSABank_DeltaDentalIL_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalIL', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_ADR601_DDIL_954259_HSAB_Claims_*.txt', 'DeltaDentalIL_schema.xml', 'HSAB', 'DeltaDentalIL', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'DeltaDentalIL_schema.xml', 'HSAB', 'DeltaDentalIL', 'DeltaDentalILClaim', 'D');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalIL_ClaimIns', 'HSABank_DeltaDentalIL_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_ADR601_DDIL_954259_HSAB_Claims_*.txt', NULL, 'HSAB', 'DeltaDentalIL', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_DeltaDentalIL_ClaimIns','HSABank_DeltaDentalIL_ClaimIns','Y','Y');


-- DeltaDentalMA
insert into CXCMapMaster (MapId, TableName, MapType) values ('DeltaDentalMAClaim', 'Claim', 'DeltaDentalMAClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'AdjustmentType', 'AdjustmentCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'AmtCharged', 'BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'AmtPaid', 'PaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ClaimNumber', 'ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ClaimRecordNum', 'LineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'Coins', 'CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'Copay', 'CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'DependencyCode', 'RelationshipCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PatientFirstName', 'MemberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PatientDOB', 'MemberDOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PatientLastName', 'MemberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PayorId', 'MemberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'PlanId', 'PlanID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProcedureCode', 'ProcedureCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderAddress1', 'BusinessAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderAddress2', 'BusinessAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderCity', 'BusinessCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderId', 'BillingNPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderName', 'BusinessName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderState', 'BusinessState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ProviderZip', 'BusinessZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ReimbursementDate', 'PayDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'RenderingProviderFirstName', 'ProviderFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'RenderingProviderLastName', 'ProviderLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'ServiceFrom', 'ServiceDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'SubscriberId', 'MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'TotalPatientLiability', 'PatientPaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('DeltaDentalMAClaim', 'UserDefined1', 'ProviderNPI'); 


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'DeltaDentalMA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
values ('HSABank_DeltaDentalMA_ClaimIns','HSABank_DeltaDentalMA_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\DeltaDentalMA', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMA_139388_HSAB_Claims_*.txt', 'DeltaDentalMA_schema.xml', 'HSAB', 'DeltaDentalMA', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'INSERT_DENTAL_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'DeltaDentalMA_schema.xml', 'HSAB', 'DeltaDentalMA', 'DeltaDentalMAClaim', 'D');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_DeltaDentalMA_ClaimIns', 'HSABank_DeltaDentalMA_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_DDMA_139388_HSAB_Claims_*.txt', NULL, 'HSAB', 'DeltaDentalMA', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_DeltaDentalMA_ClaimIns','HSABank_DeltaDentalMA_ClaimIns','Y','Y');



--EyeMed Vision Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_EyeMedVisionClaim','Claim','HSAB_EyeMedVisionClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','ClaimNumber','CLAIM_NUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','EmployeeFirstName','PARTICIPANT_FIRST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','EmployeeMiddleName','PARTICIPANT_MIDDLE_INITIAL');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','EmployeeLastName','PARTICIPANT_LAST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','GroupId','EMPLOYER_TAX_ID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PatientFirstName','PATIENT_FIRST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PatientLastName','PATIENT_LAST_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PatientMiddleName','PATIENT_MIDDLE_INITIAL');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','PayorId','PARTICIPANT_SSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderAddress1','PROVIDER_ADDRESS1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderAddress2','PROVIDER_ADDRESS2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderCity','PROVIDER_CITY');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderName','PROVIDER_NAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderState','PROVIDER_STATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HSAB_EyeMedVisionClaim','ProviderZip','PROVIDER_ZIP');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','ServiceFrom', 'SERVICE_START_DATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','TotalPatientLiability','CLAIM_AMOUNT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','UserDefined1','CLAIM_TYPE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_EyeMedVisionClaim','UserDefined2','PROVIDER_COUNTRY');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'EyeMed', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_EyeMed_Vision_ClaimIns','HSABank_EyeMed_Vision_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\EyeMed', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_EyeMed_895452_HSAB_Claims_*.csv', null, 'HSAB', 'EYEMED', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'EyeMed_Vision_schema.xml', 'HSAB', 'EYEMED', 'HSAB_EyeMedVisionClaim', 'V');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_EyeMed_Vision_ClaimIns', 'HSABank_EyeMed_Vision_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_EyeMed_895452_HSAB_Claims_*.csv', null, 'HSAB', 'EYEMED', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_EyeMed_Vision_ClaimIns','HSABank_EyeMed_Vision_ClaimIns','Y','Y');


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
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HorizonBCBSNJ_Medical_schema.xml', 'HSAB', 'HBCBCBSNJ', 'HorizonBCBSNJMedicalClaim', null);

insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'HSABank_Horizon_BCBSNJ_Medical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_HorizonBCBSNJ_173699_HSAB_Claims_*.txt', null, 'HSAB', 'HBCBCBSNJ', null);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Horizon_BCBSNJ_Medical_ClaimIns','HSABank_Horizon_BCBSNJ_Medical_ClaimIns','Y','Y');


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


--Luminare Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_LuminareClaim','Claim','HSAB_LuminareClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','AdjustmentType','Adjudication_Status_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','AmtCharged','Billed_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','AmtPaid','Amount_Paid_By_Plan');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ClaimNumber','Claim_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ClaimRecordNum','Claim_Line_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','DependencyCode','Member_Person_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','DivisionId','Employer_Division_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','EmployerName','Employer_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','GroupId','Employer_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','InNetwork','Network_Flag');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','Location','Employer_Location_Group');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','Deductible','Deductible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','Coins','Coinsurance_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','Copay','Copay_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientFirstName','Member_First_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientLastName','Member_Last_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientId','Alternate_Member_ID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientSSN','Member_SSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PayorId','Subscriber_SSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PlanId','Plan_Type_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProcedureCode','Procedure_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderAddress1', 'Service_Provider_Address1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderAddress2', 'Service_Provider_Address2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderCity', 'Service_Provider_City');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderId', 'Billing_Provider_TIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderName','Service_Provider_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderNum','Billing_Provider_NPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderState','Service_Provider_State');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderZip','Service_Provider_Zip');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ReimbursementDate','Claim_Paid_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ServiceFrom', 'Service_From_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ServiceTo', 'Service_To_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ServiceTypeCode', 'Claim_Type');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','SubscriberId', 'Alternate_ID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','TotalPatientLiability', 'Pt_Responsibility_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined1', 'Billing_Provider_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined2', 'Employer_Parent_Group');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined3', 'Ineligible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined4', 'Plan_Limit_Exclusion');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined5', 'Primary_Carrier_Payment');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined8', 'Employer_Client_Group');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'Luminare', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Luminare_ClaimIns','HSABank_Luminare_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Luminare', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Luminare_463015_HSAB_Claims_*.txt', null, 'HSAB', 'Luminare', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Luminare_schema.xml', 'HSAB', 'Luminare', 'HSAB_LuminareClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Luminare_463015_HSAB_Claims_*.txt', null, 'HSAB', 'Luminare', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Luminare_ClaimIns','HSABank_Luminare_ClaimIns','Y','Y');



--Medica Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_MedicaClaim','Claim','HSAB_MedicaClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','AdjustmentType','OriginalorAdjustedClaim');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ClaimNumber','ClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','Coins','CoinsuranceAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','Copay','CopaymentAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','Deductible','DeductibleAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','DependencyCode','MemberDependentCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','EmployeeFirstName','SubscriberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','EmployeeLastName','SubscriberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','EmployerName','GroupName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','GroupId','GroupNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientFirstName','MemberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientLastName','MemberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientId','MemberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PatientDOB','MemberDateofBirth');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderAddress1', 'ProviderAddress1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderAddress2', 'ProviderAddress2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderCity', 'ProviderCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderId', 'ProviderNPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderName','ProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderState','ProviderState');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ProviderZip','ProviderZIPCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ReimbursementDate','PaidDate');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ServiceFrom', 'StartingDateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','ServiceTo', 'EndingDateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','UserDefined2', 'CoordinationofBenefitsFlag');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','UserDefined3', 'ClaimType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_MedicaClaim','UserDefined4', 'PatientAccountNumber');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'Medica', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Medica_ClaimIns','HSABank_Medica_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Medica', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Medica_884758_HSAB_Claims_*.txt', null, 'HSAB', 'Medica', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Medica_schema.xml', 'HSAB', 'Medica', 'HSAB_MedicaClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Medica_ClaimIns', 'HSABank_Medica_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Medica_884758_HSAB_Claims_*.txt', null, 'HSAB', 'Medica', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Medica_ClaimIns','HSABank_Medica_ClaimIns','Y','Y');



--ModaHealth Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_ModaHealthClaim','Claim','HSAB_ModaHealthClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ClaimNumber','CLAIMNUMBER');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','EmployeeFirstName','SUBSCRIBERFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','EmployeeLastName','SUBSCRIBERLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','GroupId','EMPLOYERGROUPID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','PatientFirstName','CLAIMANTFIRSTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','PatientLastName','CLAIMANTLASTNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','PayorId','EMPLOYEEID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ProviderId', 'PROVIDERTAXID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ProviderName','PROVIDERNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ServiceFrom', 'BEGINDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','ServiceTo', 'ENDDATE');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','SubscriberId', 'SUBSCRIBERID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_ModaHealthClaim','TotalPatientLiability', 'PATIENTLIABILITY');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'ModaHealth', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_ModaHealth_ClaimIns','HSABank_ModaHealth_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\ModaHealth', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_ModaHealth_*_HSAB_Claims_*.csv', null, 'HSAB', 'ModaHealth', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'ModaHealth_schema.xml', 'HSAB', 'ModaHealth', 'HSAB_ModaHealthClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_ModaHealth_ClaimIns', 'HSABank_ModaHealth_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_ModaHealth_*_HSAB_Claims_*.csv', null, 'HSAB', 'ModaHealth', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_ModaHealth_ClaimIns','HSABank_ModaHealth_ClaimIns','Y','Y');


-- Regence Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) values ('HSAB_RegenceClaim', 'Claim', 'HSAB_RegenceClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'AdjustmentType', 'ClaimStatus');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ClaimNumber', 'ClaimID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ClaimRecordNum', 'ClaimLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'EmployeeFirstName', 'SubscriberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'EmployeeLastName', 'SubscriberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'EmployerName', 'GroupName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'GroupId', 'GroupID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientFirstName', 'MemberFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientId', 'MemberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientLastName', 'MemberLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PatientSSN', 'MemberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'PayorId', 'SubscriberSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderAddress1', 'BillingProviderAddressLine1');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderAddress2', 'BillingProviderAddressLine2');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderCity', 'BillingProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderId', 'BillingProviderNPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderName', 'BillingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderState', 'BillingProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ProviderZip', 'BillingProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ReimbursementDate', 'ClaimPaidDt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'RenderingProviderLastName', 'ServicingProviderName');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ServiceFrom', 'ServiceBeginDt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'ServiceTo', 'ServiceEndDt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'SubscriberId', 'SubscriberID');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'TotalPatientLiability', 'TotalClmPatRespAmt');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'UserDefined1', 'PatientProviderAccountNo');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'UserDefined2', 'ServicingProviderNPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) values ('HSAB_RegenceClaim', 'UserDefined3', 'ParentGroupID');


insert into FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'Regence', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId, FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', CAST(0x00009D8E00000000 AS DateTime), 3, 'N', '1,2,3,4,5,6');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Regence', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_CAMBIA_940655_HSAB_Claims_*.txt', 'Regence_Medical_Schema.xml', 'HSAB', 'Regence', NULL);

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType]) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'Regence_Medical_schema.xml', 'HSAB', 'Regence', 'HSAB_RegenceClaim', 'H');

insert into LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType]) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_CAMBIA_940655_HSAB_Claims_*.txt', NULL, 'HSAB', 'Regence', NULL);

insert into FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess) 
values ('HSABank_Regence_ClaimIns', 'HSABank_Regence_ClaimIns', 'Y', 'Y');



--UHC Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('HSAB_UHCMedicalClaim','Claim','HSAB_UHCMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','AdjustmentType','CLM_EVNT_TYP_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ClaimNumber','CLM_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ClaimRecordNum','ADJD_MED_CLM_SRVC_LN_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','CoIns','COINS_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','Copay','TOT_COPAY_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','Deductible','DED_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','DependencyCode','REL_TYP_NRML_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','EmployeeFirstName','EE_GIV_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','EmployeeMiddleName','EE_MIDL_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','EmployeeLastName','EE_FAM_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','InNetwork','INN_PLN_IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','LOB','POL_ORIG_SRC_SYS_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','Location','PLSRV_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientFirstName','MBR_GIV_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientId','PTNT_ACCT_NUM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientDOB','MBR_BTH_DT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientGender','MBR_GDR_TYP_NRML_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientLastName','MBR_FAM_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PayorId','EE_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PlanId','CUST_CONTR_PLN_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProcedureCode','BIL_PROC_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderAddress1','BIL_PROV_ADR_LN_1_TXT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderAddress2','BIL_PROV_ADR_LN_2_TXT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderCity','BIL_PROV_CTY_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderId','BIL_PROV_TIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderName','BIL_PROV_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderNum','BIL_PROV_NPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderState','BIL_PROV_ST_PRVC_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderZip','BIL_PROV_PST_CD');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','RenderingProviderLastName','RNDR_PROV_NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ServiceFrom','SRVC_STRT_DT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ServiceTo','SRVC_END_DT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ServiceTypeCode','SRVC_CATGY_LVL_3_DESC');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','TotalPatientLiability','MED_PTNT_RESP_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','UserDefined1','TOT_PNLTY_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','UserDefined2','COB_MBR_RESP_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','UserDefined3','CLM_SRVC_LN_STS');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','UserDefined4','CUST_CONTR_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','UserDefined5','CONTR_OPT_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','UserDefined9','MBR_CRD_CD');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_UHC_Medical_ClaimIns','HSABank_UHC_Medical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\UHC', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_UHC_102266_HSAB_Claims_*.txt', null, 'HSAB', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHC_Medical_schema.xml', 'HSAB', 'UHC', 'HSAB_UHCMedicalClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_UHC_102266_HSAB_Claims_*.txt', null, 'HSAB', 'UHC', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_UHC_Medical_ClaimIns','HSABank_UHC_Medical_ClaimIns','Y','Y');



--VSP Vision Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_VSPVisionClaim','Claim','HSAB_VSPVisionClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','ClaimNumber','CLMNBR');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','DependencyCode','PATRELCD');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','DivisionId','DIVPRCDID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','EmployeeFirstName','MBRFNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','EmployeeLastName','MBRLNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','GroupId','GRPBILLID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','PatientFirstName','PATFNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','PatientLastName','PATLNAME');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','PayorId','MBRID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','ServiceFrom', 'SVCDT');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_VSPVisionClaim','TotalPatientLiability','PATEXP');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'VSP', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_VSP_Vision_ClaimIns','HSABank_VSP_Vision_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\VSP', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_VSP_624745_HSAB_Claims_*.txt', null, 'HSAB', 'VSP', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'VSP_Vision_schema.xml', 'HSAB', 'VSP', 'HSAB_VSPVisionClaim', 'V');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_VSP_Vision_ClaimIns', 'HSABank_VSP_Vision_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_VSP_624745_HSAB_Claims_*.txt', null, 'HSAB', 'VSP', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_VSP_Vision_ClaimIns','HSABank_VSP_Vision_ClaimIns','Y','Y');



