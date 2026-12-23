

--Metadata for HQY Eligibility insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYEligibilityFilter','Eligibility','HQYEligibilityFilter');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','SubscriberMiddleName','ParticipantMiddleInitial');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','GracePeriodEndDate','GracePeriodEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','RunOutDate','RunOutDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','SubscriberSSN','ParticipantSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','SubscriberLastName' ,'ParticipantLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','SubscriberId','ParticipantId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','SubscriberFirstName','ParticipantFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','EIN' ,'Employer');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','BenefitEffectiveDate','CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','BenefitTermDate','CoverageEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','PlanStartDate','PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','PlanEndDate','PlanEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','TPASubscriberId','CUMBID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEligibilityFilter','UserDefined1','DebitCardSubstantiation');



INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQY_EligibilityFilterIns', N'HQY_EligibilityFilterIns', N'HQY', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_EligibilityFilterIns', N'HQY_EligibilityFilterIns', N'PULL', 1, N'ftp\HQY\tocxc\xofilter', N'staging\HQY\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQY_Eligibility_*.txt', null, 'HQY', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_EligibilityFilterIns', N'HQY_EligibilityFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'HQY', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_EligibilityFilterIns', N'HQY_EligibilityFilterIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\HQY\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'HQY_EligibilityFilter_schema.xml', 'HQY', null, 'HQYEligibilityFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_EligibilityFilterIns', N'HQY_EligibilityFilterIns', N'ARCHIVE', 4, N'staging\HQY\in\xofilter', N'archive\HQY\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQY_Eligibility_*.txt', null, 'HQY', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQY_EligibilityFilterIns', N'HQY_EligibilityFilterIns', N'Y', N'Y');




--HQY Channel Specific Filter insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYEmployerRule','EmployerRule','HQYEmployerRule');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEmployerRule','TPAEmployerId','EIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYEmployerRule','EmployerName','EmployerName');
 

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQY_ChannelSpecificFilterIns', N'HQY_ChannelSpecificFilterIns', N'HQY', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_ChannelSpecificFilterIns', N'HQY_ChannelSpecificFilterIns', N'PULL', 1, N'ftp\HQY\tocxc\xofilter', N'staging\HQY\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQY_EMPLOYER_CHANNEL_ONLY_MATCH_*.psv', null, 'HQY', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_ChannelSpecificFilterIns', N'HQY_ChannelSpecificFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'CHANNEL_SPECIFIC_FILTER', null, 'HQY', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_ChannelSpecificFilterIns', N'HQY_ChannelSpecificFilterIns', N'INSERT_CHANNEL_SPECIFIC_FILTER', 3, N'staging\HQY\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'HQY_ChannelOnlyFilter_schema.xml', 'HQY', null, 'HQYEmployerRule');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_ChannelSpecificFilterIns', N'HQY_ChannelSpecificFilterIns', N'ARCHIVE', 4, N'staging\HQY\in\xofilter', N'archive\HQY\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQY_EMPLOYER_CHANNEL_ONLY_MATCH_*.psv', null, 'HQY', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQY_ChannelSpecificFilterIns', N'HQY_ChannelSpecificFilterIns', N'Y', N'Y');




--HQY debit card transaction
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'HQYTransaction', N'Transaction', N'HQYTransaction')

INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'TPATransactionId', N'TransactionId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ServiceDate', N'ServiceDate')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'TransactionDate', N'TransactionDate')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'Amt', N'Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ProviderName', N'ProviderName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ParticipantSSN', N'ParticipantId')
--INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ParticipantId', N'ParticipantId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ParticipantFirstName', N'ParticipantFirstName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ParticipantMiddleName', N'ParticipantMiddleInitial')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ParticipantLastName', N'ParticipantLastName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'EIN', N'EmployerId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'EmployerName', N'EmployerName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'TPAParentTransactionId', N'ClaimId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYTransaction', N'ChannelCode', N'Channel')

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQY_TransactionIns', N'HQY_TransactionIns', N'HQY', N'Y', CAST(N'2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'HQY_TransactionIns', N'HQY_TransactionIns', N'PULL', 1, N'ftp\HQY\toCXC\transactions', N'staging\HQY\in\transactions', CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'HQY_Transaction_*.txt', NULL, N'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'HQY_TransactionIns', N'HQY_TransactionIns', N'INSERT_TRANSACTION', 2, N'staging\HQY\in\transactions', NULL, CAST(N'00:01:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, N'HQY_Transaction_Schema.xml', N'HQY', NULL, N'HQYTransaction', NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'HQY_TransactionIns', N'HQY_TransactionIns', N'ARCHIVE', 3, N'staging\HQY\in\transactions', N'archive\HQY\in\transactions', CAST(N'00:02:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'HQY_Transaction_*.txt', NULL, N'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES (N'HQY_TransactionIns', N'HQY_TransactionIns', N'Y', N'Y')



--HQY Check Duplicate Transactions

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_CheckDuplicateTransaction', 'HQY_CheckDuplicateTransaction', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HQY_CheckDuplicateTransaction', 'HQY_CheckDuplicateTransaction', 'CHECK_DUPLICATE_TRANSACTION', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQY', null, null, null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_CheckDuplicateTransaction','HQY_CheckDuplicateTransaction','Y','Y');


-- Validate debit card transaction
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_TransactionProc', 'HQY_TransactionProc', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_TransactionProc', 'HQY_TransactionProc', 'VALIDATE_TRANSACTION', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQY', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_TransactionProc','HQY_TransactionProc','Y','Y');



-- Match Claims with Transactions
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQY_ClaimMatch', N'HQY_ClaimMatch', N'HQY', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES (N'HQY_ClaimMatch', N'HQY_ClaimMatch', N'MATCH_CLAIM', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'HQY', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQY_ClaimMatch', N'HQY_ClaimMatch', N'Y', N'Y');


----- Generate Transaction file for Substantiated Transactions
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('HQYSubstantiatedTransactionGen', 'SubstantiatedTransaction', 'HQYSubstantiatedTransactionGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYSubstantiatedTransactionGen','TransactionType','TransactionType');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYSubstantiatedTransactionGen','TPAParentTransactionId','ClaimId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYSubstantiatedTransactionGen','TPATransactionId','TransactionID');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYSubstantiatedTransactionGen','NoteDetails','NoteDetails');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQY_Substantiated_TransactionsGen', 'HQY_Substantiated_TransactionsGen', 'GEN_SUBSTANT_TRANSACTION', 1, NULL, 'staging\HQY\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQY_CXC_Substantiated_Transactions_schema.xml', 'HQY', NULL, 'HQYSubstantiatedTransactionGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQY_Substantiated_TransactionsGen', 'HQY_Substantiated_TransactionsGen', 'PUSH', 2, 'staging\HQY\out\transactions', 'ftp\HQY\fromcxc\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQY_MAT_*.psv',NULL, 'HQY', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQY_Substantiated_TransactionsGen', 'HQY_Substantiated_TransactionsGen', 'ARCHIVE', 3, 'staging\HQY\out\transactions', 'archive\HQY\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQY_MAT_*.psv',NULL, 'HQY', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('HQY_Substantiated_TransactionsGen','HQY_Substantiated_TransactionsGen','Y','Y');



-----Generate Transaction Substantiation Audit Report----
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'HQYTransactions_Audit', N'HQYTransactions_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)
 
insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'HQYTransactions_Audit', N'HQYTransactions_Audit', N'CXCTRANSACTIONAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HQY', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'HQYTransactions_Audit', N'HQYTransactions_Audit', N'Y', N'Y')



--HQY claim validation
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQY_ClaimProc', 'HQY_ClaimProc', 'VALIDATE_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQY_ClaimProc', 'HQY_ClaimProc', 'HQY', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('HQY_ClaimProc', 'HQY_ClaimProc', 'Y', 'Y')




--HQY claim Aggregation
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_ClaimAgg', 'HQY_ClaimAgg', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_ClaimAgg', 'HQY_ClaimAgg', 'Agg_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQY', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_ClaimAgg','HQY_ClaimAgg','Y','Y');



-- Insert Consolidate claim.
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_Consolidated_ClaimIns', 'HQY_Consolidated_ClaimIns', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_Consolidated_ClaimIns', 'HQY_Consolidated_ClaimIns', 'CONSOLIDATE_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQY', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_Consolidated_ClaimIns','HQY_Consolidated_ClaimIns','Y','Y');


-- Validate Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQY_ConsolidatedClaimProc', 'HQY_ConsolidatedClaimProc', 'VALIDATE_CONSOLIDATED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQY_ConsolidatedClaimProc', 'HQY_ConsolidatedClaimProc', 'HQY', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('HQY_ConsolidatedClaimProc', 'HQY_ConsolidatedClaimProc', 'Y', 'Y')



--Generate HQY Manual Employee file
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES ('HQYManualEmployeeGen', 'Claim', 'HQYManualEmployeeGen');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYManualEmployeeGen', 'Status','Reason');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYManualEmployeeGen', 'ParticipantFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYManualEmployeeGen', 'ParticipantLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYManualEmployeeGen', 'ParticipantSSN','EmployeeSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYManualEmployeeGen', 'EIN','EmployerId');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYManualEmployeeGen', 'CarrierId','Carrier');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_ManualEmployeeGen', 'HQY_ManualEmployeeGen', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('HQY_ManualEmployeeGen', 'HQY_ManualEmployeeGen', 'GEN_MANUALEMPLOYEE', 1, NULL, 'staging\HQY\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'HQY_ManualEmployee_schema.xml', 'HQY', null, 'HQYManualEmployeeGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('HQY_ManualEmployeeGen', 'HQY_ManualEmployeeGen', 'Push_Claim', 2, 'staging\HQY\out\manual', 'ftp\HQY\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQY_MANUAL_EMPLOYEE_*.csv', null,'HQY', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HQY_ManualEmployeeGen', 'HQY_ManualEmployeeGen', 'CLAIMARCH', 3, 'staging\HQY\out\manual', 'archive\HQY\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQY_MANUAL_EMPLOYEE_*.csv', null, 'HQY', null, null, null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES ('HQY_ManualEmployeeGen','HQY_ManualEmployeeGen','Y','Y');



-----Generate Claims Audit Report
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'HQYClaims_Audit', N'HQYClaims_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)
 
insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'HQYClaims_Audit', N'HQYClaims_Audit', N'CXCCLAIMAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HQY', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'HQYClaims_Audit', N'HQYClaims_Audit', N'Y', N'Y')

 

 -- Reset XXOut Consolidated Claims & Transactions
INSERT INTO FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES('HQY_XXReset','HQY_XXReset','HQY','Y','2009-12-31 00:00:00.000',NULL)
 
INSERT INTO LifeCycle 
values('HQY_XXReset','HQY_XXReset','RESET_XXOUT_CONSOLIDATED_CLAIM',1,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'HQY',NULL,NULL,NULL,NULL,NULL)

INSERT INTO LifeCycle 
VALUES('HQY_XXReset','HQY_XXReset','RESET_XXOUT_TRANSACTION',2,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'HQY',NULL,NULL,NULL,NULL,NULL)


INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES('HQY_XXReset','HQY_XXReset','Y','Y')


--XOut Valid Consolidated Claims

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_ValidConsolidatedClaims_XOut', 'HQY_ValidConsolidatedClaims_XOut', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_ValidConsolidatedClaims_XOut', 'HQY_ValidConsolidatedClaims_XOut', 'XOUT_VALID_CONSOLIDATED_CLAIMS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQY', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_ValidConsolidatedClaims_XOut','HQY_ValidConsolidatedClaims_XOut','Y','Y');



--XOut Valid Transactions

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_ValidTransactions_XOut', 'HQY_ValidTransactions_XOut', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_ValidTransactions_XOut', 'HQY_ValidTransactions_XOut', 'XOUT_VALID_TRANSACTIONS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQY', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_ValidTransactions_XOut','HQY_ValidTransactions_XOut','Y','Y');



----- Generate Employee Claim Balance Amount file 
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('HQYEmployeeClaimBalanceAmtGen', 'ConsolidatedClaim', 'HQYEmployeeClaimBalanceAmtGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYEmployeeClaimBalanceAmtGen','EIN','EIN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYEmployeeClaimBalanceAmtGen','GroupId','TPAEmployerId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYEmployeeClaimBalanceAmtGen','ParticipantSSN','EmployeeSSN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYEmployeeClaimBalanceAmtGen','Channel','Channel');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYEmployeeClaimBalanceAmtGen','BenefitTermDate','PlanEndDate');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYEmployeeClaimBalanceAmtGen','BalanceAmt','BalanceAmount');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYEmployeeClaimBalanceAmtGen','NoteDetails','NoteDetails');	

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQY_EmployeeClaimBalance_Gen', 'HQY_EmployeeClaimBalance_Gen', 'GEN_EMPLOYEECLAIM_BALANCEAMT', 1, NULL, 'staging\HQY\out\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQY_EmployeeClaimBalanceAmt_schema.xml', 'HQY', NULL, 'HQYEmployeeClaimBalanceAmtGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQY_EmployeeClaimBalance_Gen', 'HQY_EmployeeClaimBalance_Gen', 'PUSH', 2, 'staging\HQY\out\manual', 'ftp\HQY\fromcxc\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQY_EMPLOYEECLAIMBALAMT_*.psv',NULL, 'HQY', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQY_EmployeeClaimBalance_Gen', 'HQY_EmployeeClaimBalance_Gen', 'ARCHIVE', 3, 'staging\HQY\out\manual', 'archive\HQY\out\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQY_EMPLOYEECLAIMBALAMT_*.psv',NULL, 'HQY', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('HQY_EmployeeClaimBalance_Gen','HQY_EmployeeClaimBalance_Gen','Y','Y');





-- Insert HQY Carriers Claim.

insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYCarrierClaim','Claim','HQYCarrierClaim');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','PayorId','EmployeeID');
--insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','SubscriberId','EmployeeID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','EmployeeFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','EmployeeLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','PatientSSN','PatientSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','DependencyCode','RelationshipToEmployeeCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','EIN','EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ClaimRecordNum','ServiceLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','AdjustmentType','AdjustmentType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ServiceFrom','ServiceBeginDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','Deductible','DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','CoIns','CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','TotalPatientLiability','PatientResponsibility');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ServiceType','Channel');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderName','ProviderFacilityName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderFirstName','ProviderFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderLastName','ProviderLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderId', 'ProviderTaxID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderAddress1', 'ProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderAddress2', 'ProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderState', 'ProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderCity', 'ProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProviderZip', 'ProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYCarrierClaim','ProcedureCode', 'ProcedureCode');



 -- HQY ClaimIns Lifecycle
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_ClaimIns', 'HQY_ClaimIns', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_ClaimIns', 'HQY_ClaimIns', 'PULL', 1, 'ftp\HQY\tocxc\claims', 'staging\HQY\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQY_Claim_*.txt', null, 'HQY', 'HQY', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_ClaimIns', 'HQY_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HQY\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQY_Carrier_ClaimRecord_schema.xml', 'HQY', 'HQY', 'HQYCarrierClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_ClaimIns', 'HQY_ClaimIns', 'ARCHIVE', 3, 'staging\HQY\in\claims', 'archive\HQY\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQY_Claim_*.txt', null, 'HQY', 'HQY', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_ClaimIns','HQY_ClaimIns','Y','Y');


--MetaData for Metric update

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQY_MetricUpdate', N'HQY_MetricUpdate', N'HQY', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQY_MetricUpdate', N'HQY_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'HQY', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQY_MetricUpdate', N'HQY_MetricUpdate', N'Y', N'Y');


-- Processed Flags
--Claim
insert into Flag values('NOPART', 'Filtered', 'HQY', 'Participant SSN is missing in Claim', 'Claim');
insert into Flag values('ZEROAMT', 'Filtered', 'HQY', 'Copay, Deductible and Coins are all zero', 'Claim');
insert into Flag values('ADJ', 'Filtered', 'HQY', 'Claim is an Adjustment of another Claim', 'Claim');
insert into Flag values('NEG', 'Filtered', 'HQY', 'Claim is a Reversal of another Claim', 'Claim');
insert into Flag values('TBD', 'Pending', 'HQY', 'Claim is being processed', 'Claim');
INSERT INTO Flag VALUES('CONSOLIDATED', 'Complete', 'HQY', 'Claim Lines have been consolidated', 'Claim');


--Consolidated Claim
INSERT INTO Flag VALUES('OLD', 'Filtered', 'HQY', 'Claim is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('INVGRP', 'Manual', 'HQY', 'Employer/Group is missing in Eligibility Filter', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Manual', 'HQY', 'Employee does not have a plan for Substantiation', 'ConsolidatedClaim');
--INSERT INTO Flag VALUES('NOTNEW', 'Manual', 'HQY', 'Claim is either an adjustment, or has a net negative amount', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('ONLYCOPAY', 'Filtered', 'HQY', 'Claim has only Copay', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('TOBEMATCHED', 'Pending', 'HQY', 'Claim yet to be successfully matched with Transaction(s)', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('MATCHED', 'Complete', 'HQY', 'Claim successfully matched with one or more Transaction(s)', 'ConsolidatedClaim');

----
INSERT INTO Flag VALUES('XINVGRP', 'Filtered', 'HQY', 'Claim with Employer/Group is missing in Eligibility Filter is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'HQY', 'Claim where Employee does not have a plan for Substantiation is now past Plan End', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XMATCHED', 'Pending', 'HQY', 'Claim partially matched with one or more Transaction(s) is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XTOBEMATCHED', 'Pending', 'HQY', 'Claim yet to be successfully matched with Transaction(s)  is now past Plan End', 'ConsolidatedClaim');
----
INSERT INTO Flag VALUES('XXMATCHED', 'Filtered', 'HQY', 'Claim partially matched with one or more Transaction(s) is now not Eligible', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XXTOBEMATCHED', 'Filtered', 'HQY', 'Claim yet to be successfully matched with Transaction(s) is now not Eligible', 'ConsolidatedClaim');


--Debit Card Transaction
INSERT INTO Flag VALUES('OLDTRAN', 'Filtered', 'HQY', 'Transaction is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('DUP', 'Filtered', 'HQY', 'Is a duplicate of another Transaction', 'Transaction');
INSERT INTO Flag VALUES('INVGRP','Filtered', 'HQY', 'Employer/Group is missing in Eligibility Filter', 'Transaction')
--INSERT INTO Flag VALUES('OTC', 'Filtered', 'HQY', 'Is an over-the-counter Transaction', 'Transaction');
INSERT INTO Flag VALUES('INELIGCHNL', 'Filtered', 'HQY', 'Is not an eligible Channel', 'Transaction');
INSERT INTO Flag VALUES('INVCHNL', 'Filtered', 'HQY', 'Is not a valid Channel', 'Transaction');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Filtered', 'HQY', 'Transaction date outside of plan year', 'Transaction');



INSERT INTO Flag VALUES('TOBESUBSTANTIATED', 'Pending', 'HQY', 'Transaction not considered for Substantiation', 'Transaction');
INSERT INTO Flag VALUES('NOCLAIMS', 'Pending', 'HQY', 'There are no unmatched claims for this ParticipantSSN', 'Transaction');
INSERT INTO Flag VALUES('NOMATCH', 'Pending', 'HQY', 'Transaction could not be Substantiated', 'Transaction');


INSERT INTO Flag VALUES('TPASUBSTANT', 'Filtered', 'HQY', 'Transaction substantiated by TPA', 'Transaction');
INSERT INTO Flag VALUES('CXCSUBSTANT', 'Complete', 'HQY', 'Transaction substantiated by CXC', 'Transaction');

----
INSERT INTO Flag VALUES('XINVGRP','Filtered', 'HQY', 'Transaction with Employer/Group missing in Eligibility Filter is now past Plan End', 'Transaction')
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'HQY', 'Transaction where Employee does not have a plan is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XNOCLAIMS', 'Pending', 'HQY', 'Transaction with no claims is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('XNOMATCH', 'Pending', 'HQY', 'Transaction which could not be Substantiated is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XXNOCLAIMS', 'Filtered', 'HQY', 'Transaction with no claims is now not Eligible', 'Transaction');
INSERT INTO Flag VALUES('XXNOMATCH', 'Filtered', 'HQY', 'Transaction which could not be Substantiated is now not Eligible', 'Transaction');
---
--Substantiation Transaction
INSERT INTO Flag VALUES('TBD', 'Pending', 'HQY', 'Subtantiated Transaction not sent to TPA yet', 'SubstantiatedTrans');
INSERT INTO Flag VALUES('Y', 'Complete', 'HQY', 'Subtantiated Transaction sent to TPA', 'SubstantiatedTrans');