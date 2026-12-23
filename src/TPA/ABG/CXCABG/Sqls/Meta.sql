--ABG HPHC Medical Claim Insert

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'HPHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'PULL', 1, 'ftp\ABG\toCXC\claims\HPHC', 'staging\ABG\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'extr_abghra_claim_*.txt', null, 'ABG', 'HPHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\ABG\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HPMedical_schema.xml', 'ABG', 'HPHC', 'HPMedicalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'CLAIMARCH', 3, 'staging\ABG\in\claims', 'archive\ABG\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'extr_abghra_claim_*.txt', null, 'ABG', 'HPHC', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABGHPMed_ClaimIns','ABGHPMed_ClaimIns','Y','Y');



--ABG HPHC Pharma Claim Insert
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'HPHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'PULL', 1, 'ftp\ABG\toCXC\claims\HPHC', 'staging\ABG\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'extr_abghra_pharmacy_*.txt', null, 'ABG', 'HPHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\ABG\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'HPPharma_schema.xml',  'ABG', 'HPHC', 'HPPharmaClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\ABG\in\claims', 'archive\ABG\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'extr_abghra_pharmacy_*.txt', null, 'ABG', 'HPHC', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABGHPPharma_ClaimIns','ABGHPPharma_ClaimIns','Y','Y');



-- ABG Claim Gen


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'ABG', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABG_ClaimGen','ABG_ClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'GEN_ALGCLAIM', 1, NULL, 'staging\ABG\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'ABG_ALGClaimsImport_schema.xml', 'ABG', NULL, 'ALGClaimsImport');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'PUSH', 2, 'staging\ABG\out\claims', 'ftp\ABG\fromcxc\alegeus', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'ABG_ALG_Claims_*.mbi',NULL, 'ABG', NULL, NULL);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimGen', 'ABG_ClaimGen', 'ARCHIVE', 3, 'staging\ABG\out\claims', 'archive\ABG\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'ABG_ALG_Claims_*.mbi',NULL, 'ABG', NULL, NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABG_ClaimGen','ABG_ClaimGen','Y','Y');





--Employer Plan meta data
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'ABG', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', CAST(0x00009D74011826C0 AS DateTime), 3, '', '0,1,2,3,4,5,6');



INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'PULL', 1, 'ftp\ABG\tocxc\xofilter', 'staging\ABG\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'ABG_EmployerPlan_*.csv', null, 'ABG', 'HPHC', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'TRUNCATE', 2, '', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'EMPLOYER_PLAN', null, 'ABG', 'HPHC', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'INSERT_EMPLOYER_PLAN', 3, 'staging\ABG\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', null, 'EmployerPlan_Schema.xml', 'ABG', 'HPHC', 'ABGEmployerPlanFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'ARCHIVE', 4, 'staging\ABG\in\xofilter', 'archive\ABG\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), ' ', 'ABG_EmployerPlan_*.csv', null, 'ABG', 'HPHC', null);
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('ABG_EmployerPlanIns', 'ABG_EmployerPlanIns', 'Y', 'Y');


INSERT into CXCMapMaster (MapId, TableName, MapType) Values('ABGEmployerPlanFilter','Client','ABGEmployerPlanFilter');

INSERT into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','Name','EmprName');
INSERT into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','EmployerCode','TPAEmprId');
INSERT into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','EIN','EmprId');
INSERT into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','StartDate','PlanStartDate');
INSERT into CXCMap (MapId, TableColumnName, ColumnName) Values('ABGEmployerPlanFilter','RunOutDate','PlanEndDate');
 


  
 --ABG Post Claim Insert Process
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABG_ClaimProc', 'ABG_ClaimProc', 'ABG', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABG_ClaimProc','ABG_ClaimProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimProc', 'ABG_ClaimProc', 'Validate_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'ABG', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABG_ClaimProc','ABG_ClaimProc','Y','Y');



--ABG Claim Aggregation
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABG_ClaimAgg', 'ABG_ClaimAgg', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABG_ClaimAgg','ABG_ClaimAgg',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimAgg', 'ABG_ClaimAgg', 'Agg_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'ABG', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABG_ClaimAgg', 'ABG_ClaimAgg', 'Update_PostAgg', 2, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'ABG', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABG_ClaimAgg','ABG_ClaimAgg','Y','Y');




--ABG Manual Claim Gen
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'ABGManualClaimGen', N'Claim', N'ABGManualClaimGen');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'Processed','Reason');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'ServiceType','Channel');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'EmployeeFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'EmployeeLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'PayorId','EmployeeSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'PatientFirstName', 'PatientFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'PatientLastName', 'PatientLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'PatientSSN','PatientSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'EIN','EIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'ClaimNumber','ClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'ClaimRecordNum','ServiceLineNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'AdjustmentType','AdjustmentNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'ServiceFromStr', 'ServiceFromDate');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'ServiceToStr', 'ServiceEndDate');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'ProviderName', 'ProviderName'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'CrossoverDateStr', 'CrossoverDate'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'XOFileName', 'FileName'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'ReimbursementType','ReimbursementType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'CarrierId','Carrier');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ABGManualClaimGen', 'Id', 'CXCId');

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABG_ManualClaimGen', 'ABG_ManualClaimGen', 'ABG', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
VALUES ('ABG_ManualClaimGen','ABG_ManualClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('ABG_ManualClaimGen', 'ABG_ManualClaimGen', 'GEN_MANUALCLAIM', 1, NULL, 'staging\ABG\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'ABG_ManualClaim_schema.xml', 'ABG', null, 'ABGManualClaimGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('ABG_ManualClaimGen', 'ABG_ManualClaimGen', 'GEN_MANUAL_ADJUSTMENT_CLAIM', 2, NULL, 'staging\ABG\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'ABG_ManualClaim_schema.xml', 'ABG', null, 'ABGManualClaimGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('ABG_ManualClaimGen', 'ABG_ManualClaimGen', 'Push_Claim', 3, 'staging\ABG\out\claims', 'ftp\ABG\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'ABG_MANUAL_*.csv', null,'ABG', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('ABG_ManualClaimGen', 'ABG_ManualClaimGen', 'CLAIMARCH', 4, 'staging\ABG\out\claims', 'archive\ABG\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'ABG_MANUAL_*.csv', null, 'ABG', null, null, null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES ('ABG_ManualClaimGen','ABG_ManualClaimGen','Y','Y');


--MetaData for Metric update

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'ABG_MetricUpdate', N'ABG_MetricUpdate', N'ABG', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'ABG_MetricUpdate', N'ABG_MetricUpdate', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'ABG_MetricUpdate', N'ABG_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'ABG', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'ABG_MetricUpdate', N'ABG_MetricUpdate', N'Y', N'Y');


-- ABG Audit Report
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'ABG_Audit', N'ABG_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


insert [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
values (N'ABG_Audit', N'ABG_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'ABG_Audit', N'ABG_Audit', N'CXCAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'ABG', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'ABG_Audit', N'ABG_Audit', N'Y', N'Y')