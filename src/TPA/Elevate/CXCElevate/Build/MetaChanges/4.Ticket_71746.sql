

-- Elevate Claim Gen
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType])  VALUES ('ElevateClaimGen', 'Claim', 'ElevateClaimGen')


INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'CarrierId', 'Carrier ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'GroupId', 'Employer EIN Tax ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PayorId', 'Subscriber SSN')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'EmployeeFirstName','Subscriber First Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'EmployeeMiddleName', 'Subscriber Middle Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'EmployeeLastName', 'Subscriber Last Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientFirstName', 'Patient First Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientMiddleName', 'Patient Middle Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientLastName', 'Patient Last Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientSSN', 'Patient SSN')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientDOB', 'Patient Date of Birth')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientGender', 'Patient Gender')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'DependencyCode', 'Patient Relationship to Subscriber')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientId', 'Patient Account Number')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PlanId', 'Carrier Plan ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ClaimNumber', 'Carrier Claim Number')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ClaimRecordNum', 'Service Line Number')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ReimbursementType', 'Adjustment Indicator')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ServiceFrom', 'Service Begin Date')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ServiceTo', 'Service End Date')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'Copay', 'Copay Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'Deductible', 'Deductible Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'AmtCharged', 'Billed Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'AmtAllowed', 'Insurance Allowed Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'AmtPaid', 'Insurance Paid Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'CoIns', 'Coinsurance Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'TotalPatientLiability', 'Patient Responsibility Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ReimbursementDate', 'Claim Adjudication Date')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ServiceCode', 'Service Type Code')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'QME', 'Diagnosis Code')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProcedureCode', 'Procedure Code')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'InNetwork', 'In Network')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderName', 'Provider Facility Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderFirstName', 'Provider First Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderLastName', 'Provider Last Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderId', 'Provider Tax ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderAddress1', 'Provider Billing Address1')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderAddress2', 'Provider Billing Address2')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderCity', 'Provider Billing City')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderState', 'Provider Billing State')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderZip', 'Provider Billing Zip')



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_ClaimGen','Elevate_ClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'GEN_CLAIM', 1, NULL, 'staging\Elevate\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'ElevateClaimGen_schema.xml', 'Elevate', NULL, 'ElevateClaimGen');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'PUSH', 2, 'staging\Elevate\out\claims', 'ftp\Elevate\fromcxc\Claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'elevate_*.ext',NULL, 'Elevate', NULL, NULL);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'ARCHIVE', 3, 'staging\Elevate\out\claims', 'archive\Elevate\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'elevate_*.ext',NULL, 'Elevate', NULL, NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_ClaimGen','Elevate_ClaimGen','Y','Y');

