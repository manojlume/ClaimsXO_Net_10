--Metadata for TASCST Eligibility insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('TASCSTEligibilityFilter','Eligibility','TASCSTEligibilityFilter');
 
 insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'BenefitEffectiveDate', 'CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'BenefitTermDate', 'CoverageEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'EIN', 'EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'EmployerName', 'EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'GracePeriodEndDate', 'GracePeriodEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'PlanEndDate', 'PlanEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'PlanStartDate', 'PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'RunOutDate', 'RunoutDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'SubscriberFirstName', 'ParticipantFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'SubscriberId', 'ParticipantId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'SubscriberLastName', 'ParticipantLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'SubscriberMiddleName', 'ParticipantMiddleInitial');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTEligibilityFilter', 'SubscriberSSN', 'ParticipantSSN');


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'TASCST_EligibilityFilterIns', N'TASCST_EligibilityFilterIns', N'TASCST', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'TASCST_EligibilityFilterIns', N'TASCST_EligibilityFilterIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'TASCST_EligibilityFilterIns', N'TASCST_EligibilityFilterIns', N'PULL', 1, N'ftp\TASC\STXO\tocxc\xofilter', N'staging\TASCST\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'TASCST_Eligibility_*.csv', null, 'TASCST', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'TASCST_EligibilityFilterIns', N'TASCST_EligibilityFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'TASCST', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'TASCST_EligibilityFilterIns', N'TASCST_EligibilityFilterIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\TASCST\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'TASCST_EligibilityFilter_schema.xml', 'TASCST', null, 'TASCSTEligibilityFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'TASCST_EligibilityFilterIns', N'TASCST_EligibilityFilterIns', N'ARCHIVE', 4, N'staging\TASCST\in\xofilter', N'archive\TASCST\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'TTASCST_Eligibility_*.csv', null, 'TASCST', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'TASCST_EligibilityFilterIns', N'TASCST_EligibilityFilterIns', N'Y', N'Y');




--TASCST claim validation
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('TASCST_ClaimProc', 'TASCST_ClaimProc', 'VALIDATE_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('TASCST_ClaimProc', 'TASCST_ClaimProc', 'TASCST', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('TASCST_ClaimProc', 'TASCST_ClaimProc', 'Y', 'Y')

--TASCST claim Aggregation
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_ClaimAgg', 'TASCST_ClaimAgg', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('TASCST_ClaimAgg','TASCST_ClaimAgg',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_ClaimAgg', 'TASCST_ClaimAgg', 'Agg_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'TASCST', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_ClaimAgg','TASCST_ClaimAgg','Y','Y');



-- Insert Consolidate claim.
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_Consolidated_ClaimIns', 'TASCST_Consolidated_ClaimIns', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
VALUES ('TASCST_Consolidated_ClaimIns','TASCST_Consolidated_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_Consolidated_ClaimIns', 'TASCST_Consolidated_ClaimIns', 'CONSOLIDATE_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'TASCST', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_Consolidated_ClaimIns','TASCST_Consolidated_ClaimIns','Y','Y');




-- Validate Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('TASCST_ConsolidatedClaimProc', 'TASCST_ConsolidatedClaimProc', 'VALIDATE_CONSOLIDATED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('TASCST_ConsolidatedClaimProc', 'TASCST_ConsolidatedClaimProc', 'TASCST', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('TASCST_ConsolidatedClaimProc', 'TASCST_ConsolidatedClaimProc', 'Y', 'Y')



--TASCST debit card transaction
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'TASCSTTransaction', N'Transaction', N'TASCSTTransaction')

INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'TPATransactionId', N'TransactionId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'ServiceDate', N'DateOfService')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'TransactionDate', N'TransactionDate')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'Amt', N'Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'ProviderName', N'ProviderName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'ParticipantSSN', N'ParticipantSSN')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'ParticipantId', N'ParticipantId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'ParticipantFirstName', N'ParticipantFirstName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'ParticipantMiddleName', N'ParticipantMiddleInitial')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'ParticipantLastName', N'ParticipantLastName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'EIN', N'EmployerId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'EmployerName', N'EmployerName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'TASCSTTransaction', N'Channel', N'Channel')


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'TASCST_TransactionIns', N'TASCST_TransactionIns', N'TASCST', N'Y', CAST(N'2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) VALUES (N'TASCST_TransactionIns', N'TASCST_TransactionIns', CAST(N'2010-05-12 17:00:00.000' AS DateTime), 3, N'N', N'0,1,2,3,4,5,6')

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'TASCST_TransactionIns', N'TASCST_TransactionIns', N'PULL', 1, N'ftp\TASC\STXO\toCXC\transactions', N'staging\TASCST\in\transactions', CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'TASCST_Transaction_*.csv', NULL, N'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'TASCST_TransactionIns', N'TASCST_TransactionIns', N'INSERT_TRANSACTION', 2, N'staging\TASCST\in\transactions', NULL, CAST(N'00:01:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, N'TASCST_Transaction_Schema.xml', N'TASCST', NULL, N'TASCSTTransaction', NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'TASCST_TransactionIns', N'TASCST_TransactionIns', N'ARCHIVE', 3, N'staging\TASCST\in\transactions', N'archive\TASCST\in\transactions', CAST(N'00:02:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'TASCST_Transaction_*.csv', NULL, N'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES (N'TASCST_TransactionIns', N'TASCST_TransactionIns', N'Y', N'Y')


--TASCST Check Duplicate Transactions

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_CheckDuplicateTransaction', 'TASCST_CheckDuplicateTransaction', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('TASCST_CheckDuplicateTransaction','TASCST_CheckDuplicateTransaction',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('TASCST_CheckDuplicateTransaction', 'TASCST_CheckDuplicateTransaction', 'CHECK_DUPLICATE_TRANSACTION', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'TASCST', null, null, null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_CheckDuplicateTransaction','TASCST_CheckDuplicateTransaction','Y','Y');


-- Validate debit card transaction
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_TransactionProc', 'TASCST_TransactionProc', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('TASCST_TransactionProc','TASCST_TransactionProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_TransactionProc', 'TASCST_TransactionProc', 'VALIDATE_TRANSACTION', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'TASCST', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_TransactionProc','TASCST_TransactionProc','Y','Y');




--Finalized Claims Insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('TASCSTTPAFinalizedClaim','FinalizedClaim','TASCSTTPAFinalizedClaim'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTTPAFinalizedClaim','ClaimNumber','ClaimNumber');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_TPAFinalized_ClaimIns', 'TASCST_TPAFinalized_ClaimIns', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_TPAFinalized_ClaimIns', 'TASCST_TPAFinalized_ClaimIns', 'PULL', 1, 'ftp\TASC\STXO\tocxc\finalizedClaims', 'staging\TASCST\in\finalizedClaims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_Filter_Claim_*.csv', null, 'TASCST', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_TPAFinalized_ClaimIns', 'TASCST_TPAFinalized_ClaimIns', 'INSERT_FINALIZED_CLAIM', 2, 'staging\TASCST\in\finalizedClaims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TASCST_Filter_Claim_schema.xml', 'TASCST', null, 'TASCSTTPAFinalizedClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_TPAFinalized_ClaimIns', 'TASCST_TPAFinalized_ClaimIns', 'ARCHIVE', 3, 'staging\TASCST\in\finalizedClaims', 'archive\TASCST\in\finalizedClaims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_Filter_Claim_*.csv', null, 'TASCST', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_TPAFinalized_ClaimIns','TASCST_TPAFinalized_ClaimIns','Y','Y');


-- Validate TPA Finalized Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('TASCST_TPAFinalizedClaimProc', 'TASCST_TPAFinalizedClaimProc', 'VALIDATE_TPA_FINALIZED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('TASCST_TPAFinalizedClaimProc', 'TASCST_TPAFinalizedClaimProc', 'TASCST', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('TASCST_TPAFinalizedClaimProc', 'TASCST_TPAFinalizedClaimProc', 'Y', 'Y')


-- Lock & Reverse TPA Finalized Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('TASCST_TPAFinalizedClaimRev', 'TASCST_TPAFinalizedClaimRev', 'PROCESS_TPA_FINALIZED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('TASCST_TPAFinalizedClaimRev', 'TASCST_TPAFinalizedClaimRev', 'TASCST', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('TASCST_TPAFinalizedClaimRev', 'TASCST_TPAFinalizedClaimRev', 'Y', 'Y')





--Finalized Transactions Insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('TASCSTTPAFinalizedTransaction','FinalizedTransaction','TASCSTTPAFinalizedTransaction'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('TASCSTTPAFinalizedTransaction','TPATransactionId','TransactionId');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_TPAFinalized_TransactionIns', 'TASCST_TPAFinalized_TransactionIns', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_TPAFinalized_TransactionIns', 'TASCST_TPAFinalized_TransactionIns', 'PULL', 1, 'ftp\TASC\STXO\tocxc\finalizedTransactions', 'staging\TASCST\in\finalizedTransactions', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_Filter_Transaction_*.csv', null, 'TASCST', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_TPAFinalized_TransactionIns', 'TASCST_TPAFinalized_TransactionIns', 'INSERT_FINALIZED_TRANSACTION', 2, 'staging\TASCST\in\finalizedTransactions', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TASCST_Filter_Transaction_schema.xml', 'TASCST', null, 'TASCSTTPAFinalizedTransaction');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_TPAFinalized_TransactionIns', 'TASCST_TPAFinalized_TransactionIns', 'ARCHIVE', 3, 'staging\TASCST\in\finalizedTransactions', 'archive\TASCST\in\finalizedTransactions', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_Filter_Transaction_*.csv', null, 'TASCST', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_TPAFinalized_TransactionIns','TASCST_TPAFinalized_TransactionIns','Y','Y');


-- Validate TPA Finalized Transactions
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('TASCST_TPAFinalizedTxnProc', 'TASCST_TPAFinalizedTxnProc', 'VALIDATE_TPA_FINALIZED_TXN', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('TASCST_TPAFinalizedTxnProc', 'TASCST_TPAFinalizedTxnProc', 'TASCST', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('TASCST_TPAFinalizedTxnProc', 'TASCST_TPAFinalizedTxnProc', 'Y', 'Y')


-- Lock & Reverse TPA Finalized Transactions
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('TASCST_TPAFinalizedTxnRev', 'TASCST_TPAFinalizedTxnRev', 'PROCESS_TPA_FINALIZED_TXN', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'TASCST', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('TASCST_TPAFinalizedTxnRev', 'TASCST_TPAFinalizedTxnRev', 'TASCST', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('TASCST_TPAFinalizedTxnRev', 'TASCST_TPAFinalizedTxnRev', 'Y', 'Y')





--Generate TASCST Manual Employee file
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES ('TASCSTManualEmployeeGen', 'Claim', 'TASCSTManualEmployeeGen');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('TASCSTManualEmployeeGen', 'Status','Reason');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('TASCSTManualEmployeeGen', 'ParticipantFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('TASCSTManualEmployeeGen', 'ParticipantLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('TASCSTManualEmployeeGen', 'ParticipantSSN','EmployeeSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('TASCSTManualEmployeeGen', 'EIN','EmployerId');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('TASCSTManualEmployeeGen', 'CarrierId','Carrier');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_ManualEmployeeGen', 'TASCST_ManualEmployeeGen', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('TASCST_ManualEmployeeGen','TASCST_ManualEmployeeGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('TASCST_ManualEmployeeGen', 'TASCST_ManualEmployeeGen', 'GEN_MANUALEMPLOYEE', 1, NULL, 'staging\TASCST\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'CXC_TASCST_ManualEmployee_schema.xml', 'TASCST', null, 'TASCSTManualEmployeeGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('TASCST_ManualEmployeeGen', 'TASCST_ManualEmployeeGen', 'Push_Claim', 2, 'staging\TASCST\out\manual', 'ftp\TASC\STXO\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'TASCST_MANUAL_EMPLOYEE_*.csv', null,'TASCST', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('TASCST_ManualEmployeeGen', 'TASCST_ManualEmployeeGen', 'CLAIMARCH', 3, 'staging\TASCST\out\manual', 'archive\TASCST\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'TASCST_MANUAL_EMPLOYEE_*.csv', null, 'TASCST', null, null, null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES ('TASCST_ManualEmployeeGen','TASCST_ManualEmployeeGen','Y','Y');



--Generate Claims Audit Report
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'TASCST_Claims_Audit', N'TASCST_Claims_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


insert [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
values (N'TASCST_Claims_Audit', N'TASCST_Claims_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'TASCST_Claims_Audit', N'TASCST_Claims_Audit', N'CXCCLAIMAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'TASCST', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'TASCST_Claims_Audit', N'TASCST_Claims_Audit', N'Y', N'Y')




-- Reset XXOut Consolidated Claims & Transactions
INSERT INTO FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES('TASCST_XXReset','TASCST_XXReset','TASCST','Y','2009-12-31 00:00:00.000',NULL)


INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
VALUES ('TASCST_XXReset','TASCST_XXReset',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT INTO LifeCycle 
values('TASCST_XXReset','TASCST_XXReset','RESET_XXOUT_CONSOLIDATED_CLAIM',1,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'TASCST',NULL,NULL,NULL,NULL,NULL)
INSERT INTO LifeCycle 
VALUES('TASCST_XXReset','TASCST_XXReset','RESET_XXOUT_TRANSACTION',2,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'TASCST',NULL,NULL,NULL,NULL,NULL)


INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES('TASCST_XXReset','TASCST_XXReset','Y','Y')





--XOut Valid Consolidated Claims

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_ValidConsolidatedClaims_XOut', 'TASCST_ValidConsolidatedClaims_XOut', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('TASCST_ValidConsolidatedClaims_XOut','TASCST_ValidConsolidatedClaims_XOut',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_ValidConsolidatedClaims_XOut', 'TASCST_ValidConsolidatedClaims_XOut', 'XOUT_VALID_CONSOLIDATED_CLAIMS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'TASCST', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_ValidConsolidatedClaims_XOut','TASCST_ValidConsolidatedClaims_XOut','Y','Y');




--XOut Valid Transactions

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCST_ValidTransactions_XOut', 'TASCST_ValidTransactions_XOut', 'TASCST', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('TASCST_ValidTransactions_XOut','TASCST_ValidTransactions_XOut',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCST_ValidTransactions_XOut', 'TASCST_ValidTransactions_XOut', 'XOUT_VALID_TRANSACTIONS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'TASCST', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCST_ValidTransactions_XOut','TASCST_ValidTransactions_XOut','Y','Y');





-- Match Claims with Transactions
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'TASCST_ClaimMatch', N'TASCST_ClaimMatch', N'TASCST', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'TASCST_ClaimMatch', N'TASCST_ClaimMatch', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES (N'TASCST_ClaimMatch', N'TASCST_ClaimMatch', N'MATCH_CLAIM', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'TASCST', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'TASCST_ClaimMatch', N'TASCST_ClaimMatch', N'Y', N'Y');



-- Generate Transaction file for Substantiated Transactions
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('TASCSTSubstantiatedTransactionGen', 'SubstantiatedTransaction', 'TASCSTSubstantiatedTransactionGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('TASCSTSubstantiatedTransactionGen','TransactionType','TransactionType');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('TASCSTSubstantiatedTransactionGen','TPAParentTransactionId','ClaimId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('TASCSTSubstantiatedTransactionGen','TPATransactionId','TransactionID');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('TASCSTSubstantiatedTransactionGen','NoteDetails','NoteDetails');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('TASCST_Substantiated_TransactionsGen', 'TASCST_Substantiated_TransactionsGen', 'GEN_SUBSTANT_TRANSACTION', 1, NULL, 'staging\TASCST\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CXC_TASCST_SubstantiatedTransaction_schema.xml', 'TASCST', NULL, 'TASCSTSubstantiatedTransactionGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('TASCST_Substantiated_TransactionsGen', 'TASCST_Substantiated_TransactionsGen', 'PUSH', 2, 'staging\TASCST\out\transactions', 'ftp\TASC\STXO\fromcxc\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'TASCST_MAT_*.csv',NULL, 'TASCST', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('TASCST_Substantiated_TransactionsGen', 'TASCST_Substantiated_TransactionsGen', 'ARCHIVE', 3, 'staging\TASCST\out\transactions', 'archive\TASCST\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'TASCST_MAT_*.csv',NULL, 'TASCST', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('TASCST_Substantiated_TransactionsGen','TASCST_Substantiated_TransactionsGen','Y','Y');




-----Generate Transaction Substantiation Audit Report----
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'TASCSTTransactions_Audit', N'TASCSTTransactions_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


insert [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
values (N'TASCSTTransactions_Audit', N'TASCSTTransactions_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'TASCSTTransactions_Audit', N'TASCSTTransactions_Audit', N'CXCTRANSACTIONAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'TASCST', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'TASCSTTransactions_Audit', N'TASCSTTransactions_Audit', N'Y', N'Y')





--MetaData for Metric update

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'TASCST_MetricUpdate', N'TASCST_MetricUpdate', N'TASCST', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'TASCST_MetricUpdate', N'TASCST_MetricUpdate', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'TASCST_MetricUpdate', N'TASCST_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'TASCST', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'TASCST_MetricUpdate', N'TASCST_MetricUpdate', N'Y', N'Y');





--------------------------------------------------------------------------------------------------------------------
----------------------PROCESSED/STATUS FLAGS---------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------------------------


--Claim
insert into Flag values('NOPART', 'Filtered', 'TASCST', 'Participant SSN is missing in Claim', 'Claim');
insert into Flag values('ZEROAMT', 'Filtered', 'TASCST', 'Copay, Deductible and Coins are all zero', 'Claim');
insert into Flag values('DUP', 'Filtered', 'TASCST', 'Claim is a duplicate of another Claim', 'Claim');
insert into Flag values('ADJ', 'Filtered', 'TASCST', 'Claim is an Adjustment of another Claim', 'Claim');
insert into Flag values('NEG', 'Filtered', 'TASCST', 'Claim is a Reversal of another Claim', 'Claim');
insert into Flag values('HANDLED', 'Filtered', 'TASCST', 'TPA has already handled this Claim', 'Claim');
insert into Flag values('TBD', 'Pending', 'TASCST', 'Claim is being processed', 'Claim');
INSERT INTO Flag VALUES('CONSOLIDATED', 'Complete', 'TASCST', 'Claim Lines have been consolidated', 'Claim');


--Consolidated Claim
INSERT INTO Flag VALUES('OLD', 'Filtered', 'TASCST', 'Claim is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('INVGRP', 'Manual', 'TASCST', 'Employer/Group is missing in Eligibility Filter', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Manual', 'TASCST', 'Employee does not have a plan for Substantiation', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('TOBEMATCHED', 'Pending', 'TASCST', 'Claim yet to be successfully matched with Transaction(s)', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('MATCHED', 'Complete', 'TASCST', 'Claim successfully matched with one or more Transaction(s)', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XINVGRP', 'Filtered', 'TASCST', 'Claim with Employer/Group is missing in Eligibility Filter is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'TASCST', 'Claim where Employee does not have a plan for Substantiation is now past Plan End', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XMATCHED', 'Pending', 'TASCST', 'Claim partially matched with one or more Transaction(s) is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XTOBEMATCHED', 'Pending', 'TASCST', 'Claim yet to be successfully matched with Transaction(s)  is now past Plan End', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XXMATCHED', 'Filtered', 'TASCST', 'Claim partially matched with one or more Transaction(s) is now not Eligible', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XXTOBEMATCHED', 'Filtered', 'TASCST', 'Claim yet to be successfully matched with Transaction(s) is now not Eligible', 'ConsolidatedClaim');


--Debit Card Transaction
INSERT INTO Flag VALUES('OLDTRAN', 'Filtered', 'TASCST', 'Transaction is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('DUP', 'Filtered', 'TASCST', 'Is a duplicate of another Transaction', 'Transaction');
INSERT INTO Flag values('HANDLED', 'Filtered', 'TASCST', 'TPA has already handled this Transaction', 'Transaction');
INSERT INTO Flag VALUES('LOCKED', 'Filtered', 'TASCST', 'Transaction Substantiated by TPA', 'Transaction');
INSERT INTO Flag VALUES('INVGRP','Filtered', 'TASCST', 'Employer/Group is missing in Eligibility Filter', 'Transaction')
INSERT INTO Flag VALUES('INELIGCHNL', 'Filtered', 'TASCST', 'Is not an eligible Channel', 'Transaction');
INSERT INTO Flag VALUES('INVCHNL', 'Filtered', 'TASCST', 'Is not a valid Channel', 'Transaction');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Filtered', 'TASCST', 'Transaction date outside of plan year', 'Transaction');

INSERT INTO Flag VALUES('TOBESUBSTANTIATED', 'Pending', 'TASCST', 'Transaction not considered for Substantiation', 'Transaction');
INSERT INTO Flag VALUES('NOCLAIMS', 'Pending', 'TASCST', 'There are no unmatched claims for this ParticipantSSN', 'Transaction');
INSERT INTO Flag VALUES('NOMATCH', 'Pending', 'TASCST', 'Transaction could not be Substantiated', 'Transaction');
INSERT INTO Flag VALUES('CXCSUBSTANT', 'Complete', 'TASCST', 'Transaction substantiated by CXC', 'Transaction');

 
INSERT INTO Flag VALUES('XINVGRP','Filtered', 'TASCST', 'Transaction with Employer/Group missing in Eligibility Filter is now past Plan End', 'Transaction')
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'TASCST', 'Transaction where Employee does not have a plan is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XNOCLAIMS', 'Pending', 'TASCST', 'Transaction with no claims is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('XNOMATCH', 'Pending', 'TASCST', 'Transaction which could not be Substantiated is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('XCXCSUBSTANT', 'Complete', 'TASCST', 'Transaction substantiated by CXC is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XXNOCLAIMS', 'Filtered', 'TASCST', 'Transaction with no claims is now not Eligible', 'Transaction');
INSERT INTO Flag VALUES('XXNOMATCH', 'Filtered', 'TASCST', 'Transaction which could not be Substantiated is now not Eligible', 'Transaction');



--Substantiation Transaction
INSERT INTO Flag VALUES('TBD', 'Pending', 'TASCST', 'Subtantiated Transaction not sent to TPA yet', 'SubstantiatedTrans');
INSERT INTO Flag VALUES('Y', 'Complete', 'TASCST', 'Subtantiated Transaction sent to TPA', 'SubstantiatedTrans');




