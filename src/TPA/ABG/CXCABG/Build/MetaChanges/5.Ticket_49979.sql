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