-- GDI Claim Gen
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType])  VALUES ('GDIALGClaimsImport', 'Claim', 'GDIALGClaimsImport')


INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'CarrierId', 'CarrierId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'EmployerCode', 'EmployerID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'PayorId', 'EmployeeID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'MemberSSN', 'DependentID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'PatientName', 'PatientName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'ExternalClaimNumberwithServiceCategoryCode', 'ExternalClaimNumber')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'ClaimRecordNum', 'ClaimLine')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'ClaimDisposition', 'ClaimDisposition')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'ServiceFrom', 'DateOfServiceFrom')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'ServiceTo', 'DateOfServiceTo')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'ServiceCategoryCode', 'ServiceCategoryCode')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'Deductible', 'DeductibleAmount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'CoIns', 'CoinsuranceAmount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'Copay', 'CopayAmount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'MerchantProviderName', 'MerchantProviderName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('GDIALGClaimsImport', 'Id', 'TrackingNumber')


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDI_ALGClaimGen', 'GDI_ALGClaimGen', 'GDI', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDI_ALGClaimGen','GDI_ALGClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_ALGClaimGen', 'GDI_ALGClaimGen', 'GEN_ALG_CLAIM', 1, NULL, 'staging\GDI\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'ALGClaimsImport_schema.xml', 'GDI', NULL, 'GDIALGClaimsImport');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_ALGClaimGen', 'GDI_ALGClaimGen', 'PUSH', 2, 'staging\GDI\out\claims', 'ftp\GDI\fromcxc\ALG', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'LumeLight.ClaimFeed.*.mbi',NULL, 'GDI', NULL, NULL);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_ALGClaimGen', 'GDI_ALGClaimGen', 'ARCHIVE', 3, 'staging\GDI\out\claims', 'archive\GDI\out\ALG', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'LumeLight.ClaimFeed.*.mbi',NULL, 'GDI', NULL, NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDI_ALGClaimGen','GDI_ALGClaimGen','Y','Y');



-- GDI ALG Claim Gen for Reprocess

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDI_RALGClaimGen', 'GDI_RALGClaimGen', 'GDI', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDI_RALGClaimGen','GDI_RALGClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');




INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [MapType],[ServiceType]) 
VALUES ('GDI_RALGClaimGen', 'GDI_RALGClaimGen', 'GEN_ALG_CLAIM_REPROCESS', 1, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'ALGClaimsImport_schema.xml', 'GDI',   'GDIALGClaimsImport', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_RALGClaimGen', 'GDI_RALGClaimGen', 'Push_Claim', 2, 'staging\GDI\out\claims', 'ftp\GDI\fromcxc\ALG', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'LumeLight.Reprocess.ClaimFeed.*.mbi', null,'GDI', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_RALGClaimGen', 'GDI_RALGClaimGen', 'CLAIMARCH', 3, 'staging\GDI\out\claims', 'archive\GDI\out\ALG', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'LumeLight.Reprocess.ClaimFeed.*.mbi', null, 'GDI', null, null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDI_RALGClaimGen','GDI_RALGClaimGen','Y','Y');

