


--Metadata for HQYV5 Eligibility insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYV5EligibilityFilter','Eligibility','HQYV5EligibilityFilter');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','SubscriberMiddleName','ParticipantMiddleInitial');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','GracePeriodEndDate','GracePeriodEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','RunOutDate','RunOutDate');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','SubscriberLastName' ,'ParticipantLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','SubscriberId','ParticipantId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','SubscriberFirstName','ParticipantFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','EIN' ,'EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','BenefitEffectiveDate','CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','BenefitTermDate','CoverageEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','PlanStartDate','PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','PlanEndDate','PlanEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','TPASubscriberId','CUMBID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter','UserDefined1','DebitCardSubstantiation');



INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQYV5_EligibilityFilterIns', N'HQYV5_EligibilityFilterIns', N'HQYV5', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_EligibilityFilterIns', N'HQYV5_EligibilityFilterIns', N'PULL', 1, N'ftp\HQYV5\tocxc\xofilter', N'staging\HQYV5\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQYV5_Eligibility_*.txt', null, 'HQYV5', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_EligibilityFilterIns', N'HQYV5_EligibilityFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'HQYV5', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_EligibilityFilterIns', N'HQYV5_EligibilityFilterIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\HQYV5\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'HQYV5_EligibilityFilter_schema.xml', 'HQYV5', null, 'HQYV5EligibilityFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_EligibilityFilterIns', N'HQYV5_EligibilityFilterIns', N'ARCHIVE', 4, N'staging\HQYV5\in\xofilter', N'archive\HQYV5\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQYV5_Eligibility_*.txt', null, 'HQYV5', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQYV5_EligibilityFilterIns', N'HQYV5_EligibilityFilterIns', N'Y', N'Y');





--HQYV5 Channel Specific Filter insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYV5EmployerRule','EmployerRule','HQYV5EmployerRule');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EmployerRule','TPAEmployerId','EIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EmployerRule','EmployerName','EmployerName');
 

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQYV5_ChannelSpecificFilterIns', N'HQYV5_ChannelSpecificFilterIns', N'HQYV5', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_ChannelSpecificFilterIns', N'HQYV5_ChannelSpecificFilterIns', N'PULL', 1, N'ftp\HQYV5\tocxc\xofilter', N'staging\HQYV5\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQYV5_EMPLOYER_CHANNEL_ONLY_MATCH_*.txt', null, 'HQYV5', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_ChannelSpecificFilterIns', N'HQYV5_ChannelSpecificFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'CHANNEL_SPECIFIC_FILTER', null, 'HQYV5', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_ChannelSpecificFilterIns', N'HQYV5_ChannelSpecificFilterIns', N'INSERT_CHANNEL_SPECIFIC_FILTER', 3, N'staging\HQYV5\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'HQYV5_ChannelOnlyFilter_schema.xml', 'HQYV5', null, 'HQYV5EmployerRule');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_ChannelSpecificFilterIns', N'HQYV5_ChannelSpecificFilterIns', N'ARCHIVE', 4, N'staging\HQYV5\in\xofilter', N'archive\HQYV5\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'HQYV5_EMPLOYER_CHANNEL_ONLY_MATCH_*.txt', null, 'HQYV5', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQYV5_ChannelSpecificFilterIns', N'HQYV5_ChannelSpecificFilterIns', N'Y', N'Y');





--HQYV5 debit card transaction
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'HQYV5Transaction', N'Transaction', N'HQYV5Transaction')

INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'TPATransactionId', N'TransactionId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ServiceDate', N'ServiceDate')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'TransactionDate', N'TransactionDate')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'Amt', N'Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ProviderName', N'ProviderName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ParticipantSSN', N'ParticipantId')
--INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ParticipantId', N'ParticipantId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ParticipantFirstName', N'ParticipantFirstName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ParticipantMiddleName', N'ParticipantMiddleInitial')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ParticipantLastName', N'ParticipantLastName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'EIN', N'EmployerId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'EmployerName', N'EmployerName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'TPAParentTransactionId', N'ClaimId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'HQYV5Transaction', N'ChannelCode', N'Channel')

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQYV5_TransactionIns', N'HQYV5_TransactionIns', N'HQYV5', N'Y', CAST(N'2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'HQYV5_TransactionIns', N'HQYV5_TransactionIns', N'PULL', 1, N'ftp\HQYV5\toCXC\transactions', N'staging\HQYV5\in\transactions', CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'HQYV5_Transaction_*.txt', NULL, N'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'HQYV5_TransactionIns', N'HQYV5_TransactionIns', N'INSERT_TRANSACTION', 2, N'staging\HQYV5\in\transactions', NULL, CAST(N'00:01:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, N'HQYV5_Transaction_Schema.xml', N'HQYV5', NULL, N'HQYV5Transaction', NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'HQYV5_TransactionIns', N'HQYV5_TransactionIns', N'ARCHIVE', 3, N'staging\HQYV5\in\transactions', N'archive\HQYV5\in\transactions', CAST(N'00:02:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'HQYV5_Transaction_*.txt', NULL, N'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES (N'HQYV5_TransactionIns', N'HQYV5_TransactionIns', N'Y', N'Y')


 
--HQYV5 Check Duplicate Transactions

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_CheckDuplicateTransaction', 'HQYV5_CheckDuplicateTransaction', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HQYV5_CheckDuplicateTransaction', 'HQYV5_CheckDuplicateTransaction', 'CHECK_DUPLICATE_TRANSACTION', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQYV5', null, null, null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_CheckDuplicateTransaction','HQYV5_CheckDuplicateTransaction','Y','Y');


-- Validate debit card transaction
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_TransactionProc', 'HQYV5_TransactionProc', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_TransactionProc', 'HQYV5_TransactionProc', 'VALIDATE_TRANSACTION', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQYV5', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_TransactionProc','HQYV5_TransactionProc','Y','Y');







-- Match Claims with Transactions
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQYV5_ClaimMatch', N'HQYV5_ClaimMatch', N'HQYV5', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES (N'HQYV5_ClaimMatch', N'HQYV5_ClaimMatch', N'MATCH_CLAIM', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'HQYV5', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQYV5_ClaimMatch', N'HQYV5_ClaimMatch', N'Y', N'Y');




----- Generate Transaction file for Substantiated Transactions
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('HQYV5SubstantiatedTransactionGen', 'SubstantiatedTransaction', 'HQYV5SubstantiatedTransactionGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5SubstantiatedTransactionGen','TransactionType','TransactionType');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5SubstantiatedTransactionGen','TPAParentTransactionId','ClaimId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5SubstantiatedTransactionGen','TPATransactionId','TransactionID');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5SubstantiatedTransactionGen','NoteDetails','NoteDetails');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQYV5_Substantiated_TransactionsGen', 'HQYV5_Substantiated_TransactionsGen', 'GEN_SUBSTANT_TRANSACTION', 1, NULL, 'staging\HQYV5\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQYV5_CXC_Substantiated_Transactions_schema.xml', 'HQYV5', NULL, 'HQYV5SubstantiatedTransactionGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQYV5_Substantiated_TransactionsGen', 'HQYV5_Substantiated_TransactionsGen', 'PUSH', 2, 'staging\HQYV5\out\transactions', 'ftp\HQYV5\fromcxc\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQYV5_MAT_*.psv',NULL, 'HQYV5', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQYV5_Substantiated_TransactionsGen', 'HQYV5_Substantiated_TransactionsGen', 'ARCHIVE', 3, 'staging\HQYV5\out\transactions', 'archive\HQYV5\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQYV5_MAT_*.psv',NULL, 'HQYV5', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('HQYV5_Substantiated_TransactionsGen','HQYV5_Substantiated_TransactionsGen','Y','Y');




-----Generate Transaction Substantiation Audit Report----
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'HQYV5Transactions_Audit', N'HQYV5Transactions_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)
 
insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'HQYV5Transactions_Audit', N'HQYV5Transactions_Audit', N'CXCTRANSACTIONAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HQYV5', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'HQYV5Transactions_Audit', N'HQYV5Transactions_Audit', N'Y', N'Y')

 

 --HQYV5 Check Duplicate Claims

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_CheckDuplicateClaim', 'HQYV5_CheckDuplicateClaim', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HQYV5_CheckDuplicateClaim','HQYV5_CheckDuplicateClaim',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');
 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HQYV5_CheckDuplicateClaim', 'HQYV5_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQYV5', 'HQYV5', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_CheckDuplicateClaim','HQYV5_CheckDuplicateClaim','Y','Y');



--HQYV5 claim validation
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQYV5_ClaimProc', 'HQYV5_ClaimProc', 'VALIDATE_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQYV5_ClaimProc', 'HQYV5_ClaimProc', 'HQYV5', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('HQYV5_ClaimProc', 'HQYV5_ClaimProc', 'Y', 'Y')




--HQYV5 claim Aggregation
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_ClaimAgg', 'HQYV5_ClaimAgg', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_ClaimAgg', 'HQYV5_ClaimAgg', 'Agg_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQYV5', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_ClaimAgg','HQYV5_ClaimAgg','Y','Y');




-- Insert Consolidate claim.
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_Consolidated_ClaimIns', 'HQYV5_Consolidated_ClaimIns', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_Consolidated_ClaimIns', 'HQYV5_Consolidated_ClaimIns', 'CONSOLIDATE_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQYV5', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_Consolidated_ClaimIns','HQYV5_Consolidated_ClaimIns','Y','Y');




-- Validate Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQYV5_ConsolidatedClaimProc', 'HQYV5_ConsolidatedClaimProc', 'VALIDATE_CONSOLIDATED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQYV5_ConsolidatedClaimProc', 'HQYV5_ConsolidatedClaimProc', 'HQYV5', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('HQYV5_ConsolidatedClaimProc', 'HQYV5_ConsolidatedClaimProc', 'Y', 'Y')




--Generate HQYV5 Manual Employee file
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES ('HQYV5ManualEmployeeGen', 'Claim', 'HQYV5ManualEmployeeGen');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYV5ManualEmployeeGen', 'Status','Reason');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYV5ManualEmployeeGen', 'ParticipantFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYV5ManualEmployeeGen', 'ParticipantLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYV5ManualEmployeeGen', 'ParticipantSSN','EmployeeSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYV5ManualEmployeeGen', 'EIN','EmployerId');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('HQYV5ManualEmployeeGen', 'CarrierId','Carrier');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_ManualEmployeeGen', 'HQYV5_ManualEmployeeGen', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('HQYV5_ManualEmployeeGen', 'HQYV5_ManualEmployeeGen', 'GEN_MANUALEMPLOYEE', 1, NULL, 'staging\HQYV5\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'HQYV5_ManualEmployee_schema.xml', 'HQYV5', null, 'HQYV5ManualEmployeeGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('HQYV5_ManualEmployeeGen', 'HQYV5_ManualEmployeeGen', 'Push_Claim', 2, 'staging\HQYV5\out\manual', 'ftp\HQYV5\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQYV5_MANUAL_EMPLOYEE_*.csv', null,'HQYV5', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HQYV5_ManualEmployeeGen', 'HQYV5_ManualEmployeeGen', 'CLAIMARCH', 3, 'staging\HQYV5\out\manual', 'archive\HQYV5\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQYV5_MANUAL_EMPLOYEE_*.csv', null, 'HQYV5', null, null, null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES ('HQYV5_ManualEmployeeGen','HQYV5_ManualEmployeeGen','Y','Y');






-----Generate Claims Audit Report
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'HQYV5Claims_Audit', N'HQYV5Claims_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)
 
insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'HQYV5Claims_Audit', N'HQYV5Claims_Audit', N'CXCCLAIMAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HQYV5', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'HQYV5Claims_Audit', N'HQYV5Claims_Audit', N'Y', N'Y')

 





-- Reset XXOut Consolidated Claims & Transactions
INSERT INTO FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES('HQYV5_XXReset','HQYV5_XXReset','HQYV5','Y','2009-12-31 00:00:00.000',NULL)
 
INSERT INTO LifeCycle 
values('HQYV5_XXReset','HQYV5_XXReset','RESET_XXOUT_CONSOLIDATED_CLAIM',1,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'HQYV5',NULL,NULL,NULL,NULL,NULL)

INSERT INTO LifeCycle 
VALUES('HQYV5_XXReset','HQYV5_XXReset','RESET_XXOUT_TRANSACTION',2,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'HQYV5',NULL,NULL,NULL,NULL,NULL)


INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES('HQYV5_XXReset','HQYV5_XXReset','Y','Y')





--XOut Valid Consolidated Claims

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_ValidConsolidatedClaims_XOut', 'HQYV5_ValidConsolidatedClaims_XOut', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_ValidConsolidatedClaims_XOut', 'HQYV5_ValidConsolidatedClaims_XOut', 'XOUT_VALID_CONSOLIDATED_CLAIMS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQYV5', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_ValidConsolidatedClaims_XOut','HQYV5_ValidConsolidatedClaims_XOut','Y','Y');




--XOut Valid Transactions

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_ValidTransactions_XOut', 'HQYV5_ValidTransactions_XOut', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_ValidTransactions_XOut', 'HQYV5_ValidTransactions_XOut', 'XOUT_VALID_TRANSACTIONS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'HQYV5', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_ValidTransactions_XOut','HQYV5_ValidTransactions_XOut','Y','Y');





----- Generate Employee Claim Balance Amount file 
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('HQYV5EmployeeClaimBalanceAmtGen', 'ConsolidatedClaim', 'HQYV5EmployeeClaimBalanceAmtGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5EmployeeClaimBalanceAmtGen','EIN','EIN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5EmployeeClaimBalanceAmtGen','GroupId','TPAEmployerId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5EmployeeClaimBalanceAmtGen','ParticipantSSN','EmployeeSSN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5EmployeeClaimBalanceAmtGen','Channel','Channel');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5EmployeeClaimBalanceAmtGen','BenefitTermDate','PlanEndDate');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5EmployeeClaimBalanceAmtGen','BalanceAmt','BalanceAmount');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HQYV5EmployeeClaimBalanceAmtGen','NoteDetails','NoteDetails');	

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQYV5_EmployeeClaimBalance_Gen', 'HQYV5_EmployeeClaimBalance_Gen', 'GEN_EMPLOYEECLAIM_BALANCEAMT', 1, NULL, 'staging\HQYV5\out\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQYV5_EmployeeClaimBalanceAmt_schema.xml', 'HQYV5', NULL, 'HQYV5EmployeeClaimBalanceAmtGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQYV5_EmployeeClaimBalance_Gen', 'HQYV5_EmployeeClaimBalance_Gen', 'PUSH', 2, 'staging\HQYV5\out\manual', 'ftp\HQYV5\fromcxc\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQYV5_EMPLOYEECLAIMBALAMT_*.psv',NULL, 'HQYV5', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HQYV5_EmployeeClaimBalance_Gen', 'HQYV5_EmployeeClaimBalance_Gen', 'ARCHIVE', 3, 'staging\HQYV5\out\manual', 'archive\HQYV5\out\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HQYV5_EMPLOYEECLAIMBALAMT_*.psv',NULL, 'HQYV5', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('HQYV5_EmployeeClaimBalance_Gen','HQYV5_EmployeeClaimBalance_Gen','Y','Y');






-- Insert HQYV5 Carriers Claim.

insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYV5CarrierClaim','Claim','HQYV5CarrierClaim');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','PayorId','EmployeeID');
--insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','SubscriberId','EmployeeID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','EmployeeFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','EmployeeLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','PatientSSN','PatientSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','DependencyCode','RelationshipToEmployeeCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','EIN','EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ClaimRecordNum','ServiceLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ReimbursementType','AdjustmentType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ServiceFrom','ServiceBeginDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','Deductible','DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','CoIns','CoinsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','TotalPatientLiability','PatientResponsibility');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ServiceType','Channel');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderName','ProviderFacilityName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderFirstName','ProviderFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderLastName','ProviderLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderId', 'ProviderTaxID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderAddress1', 'ProviderAddress1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderAddress2', 'ProviderAddress2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderState', 'ProviderState');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderCity', 'ProviderCity');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProviderZip', 'ProviderZip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','ProcedureCode', 'ProcedureCode');



 -- HQYV5 ClaimIns Lifecycle
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_ClaimIns', 'HQYV5_ClaimIns', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_ClaimIns', 'HQYV5_ClaimIns', 'PULL', 1, 'ftp\HQYV5\tocxc\claims', 'staging\HQYV5\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQYV5_Claim_*.txt', null, 'HQYV5', 'HQYV5', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_ClaimIns', 'HQYV5_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HQYV5\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQYV5_Carrier_ClaimRecord_schema.xml', 'HQYV5', 'HQYV5', 'HQYV5CarrierClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_ClaimIns', 'HQYV5_ClaimIns', 'ARCHIVE', 3, 'staging\HQYV5\in\claims', 'archive\HQYV5\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQYV5_Claim_*.txt', null, 'HQYV5', 'HQYV5', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_ClaimIns','HQYV5_ClaimIns','Y','Y');





--Finalized Claims Insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYV5TPAFinalizedClaim','FinalizedClaim','HQYV5TPAFinalizedClaim'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5TPAFinalizedClaim','ClaimNumber','ClaimNumber');
 
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_TPA_Finalized_ClaimIns', 'HQYV5_TPA_Finalized_ClaimIns', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_TPA_Finalized_ClaimIns', 'HQYV5_TPA_Finalized_ClaimIns', 'PULL', 1, 'ftp\HQYV5\tocxc\finalizedClaims', 'staging\HQYV5\in\finalizedClaims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQYV5_Filter_Claim_*.txt', null, 'HQYV5', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_TPA_Finalized_ClaimIns', 'HQYV5_TPA_Finalized_ClaimIns', 'INSERT_FINALIZED_CLAIM', 2, 'staging\HQYV5\in\finalizedClaims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQYV5_TPA_Finalized_Claims_schema.xml', 'HQYV5', null, 'HQYV5TPAFinalizedClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_TPA_Finalized_ClaimIns', 'HQYV5_TPA_Finalized_ClaimIns', 'ARCHIVE', 3, 'staging\HQYV5\in\finalizedClaims', 'archive\HQYV5\in\finalizedClaims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQYV5_Filter_Claim_*.txt', null, 'HQYV5', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_TPA_Finalized_ClaimIns','HQYV5_TPA_Finalized_ClaimIns','Y','Y');



--Finalized Transactions Insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYV5TPAFinalizedTransaction','FinalizedTransaction','HQYV5TPAFinalizedTransaction'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5TPAFinalizedTransaction','TPATransactionId','TransactionId');

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQYV5_TPAFinalized_TransactionIns', 'HQYV5_TPAFinalized_TransactionIns', 'HQYV5', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_TPAFinalized_TransactionIns', 'HQYV5_TPAFinalized_TransactionIns', 'PULL', 1, 'ftp\HQYV5\tocxc\finalizedTransactions', 'staging\HQYV5\in\finalizedTransactions', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQYV5_Filter_Transaction_*.txt', null, 'HQYV5', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_TPAFinalized_TransactionIns', 'HQYV5_TPAFinalized_TransactionIns', 'INSERT_FINALIZED_TRANSACTION', 2, 'staging\HQYV5\in\finalizedTransactions', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQYV5_TPA_Substantiated_Transactions_schema.xml', 'HQYV5', null, 'HQYV5TPAFinalizedTransaction');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQYV5_TPAFinalized_TransactionIns', 'HQYV5_TPAFinalized_TransactionIns', 'ARCHIVE', 3, 'staging\HQYV5\in\finalizedTransactions', 'archive\HQYV5\in\finalizedTransactions', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQYV5_Filter_Transaction_*.txt', null, 'HQYV5', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQYV5_TPAFinalized_TransactionIns','HQYV5_TPAFinalized_TransactionIns','Y','Y');




-- Validate TPA Finalized Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQYV5_TPAFinalizedClaimProc', 'HQYV5_TPAFinalizedClaimProc', 'VALIDATE_TPA_FINALIZED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQYV5_TPAFinalizedClaimProc', 'HQYV5_TPAFinalizedClaimProc', 'HQYV5', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQYV5_TPAFinalizedClaimProc', 'HQYV5_TPAFinalizedClaimProc', 'Y', 'Y')




-- Lock & Reverse TPA Finalized Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQYV5_TPAFinalizedClaimRev', 'HQYV5_TPAFinalizedClaimRev', 'PROCESS_TPA_FINALIZED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQYV5_TPAFinalizedClaimRev', 'HQYV5_TPAFinalizedClaimRev', 'HQYV5', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQYV5_TPAFinalizedClaimRev', 'HQYV5_TPAFinalizedClaimRev', 'Y', 'Y')



-- Validate TPA Finalized Transactions
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQYV5_TPAFinalizedTxnProc', 'HQYV5_TPAFinalizedTxnProc', 'VALIDATE_TPA_FINALIZED_TXN', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQYV5_TPAFinalizedTxnProc', 'HQYV5_TPAFinalizedTxnProc', 'HQYV5', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQYV5_TPAFinalizedTxnProc', 'HQYV5_TPAFinalizedTxnProc', 'Y', 'Y')



-- Lock & Reverse TPA Finalized Transactions
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQYV5_TPAFinalizedTxnRev', 'HQYV5_TPAFinalizedTxnRev', 'PROCESS_TPA_FINALIZED_TXN', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQYV5', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQYV5_TPAFinalizedTxnRev', 'HQYV5_TPAFinalizedTxnRev', 'HQYV5', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQYV5_TPAFinalizedTxnRev', 'HQYV5_TPAFinalizedTxnRev', 'Y', 'Y')



--MetaData for Metric update

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQYV5_MetricUpdate', N'HQYV5_MetricUpdate', N'HQYV5', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_MetricUpdate', N'HQYV5_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'HQYV5', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQYV5_MetricUpdate', N'HQYV5_MetricUpdate', N'Y', N'Y');







-- Processed Flags
--Claim
insert into Flag values('NOPART', 'Filtered', 'HQYV5', 'Participant SSN is missing in Claim', 'Claim');
insert into Flag values('ZEROAMT', 'Filtered', 'HQYV5', 'Copay, Deductible and Coins are all zero', 'Claim');
insert into Flag values('ADJ', 'Filtered', 'HQYV5', 'Claim is an Adjustment of another Claim', 'Claim');
insert into Flag values('NEG', 'Filtered', 'HQYV5', 'Claim is a Reversal of another Claim', 'Claim');
insert into Flag values('TBD', 'Pending', 'HQYV5', 'Claim is being processed', 'Claim');
INSERT INTO Flag VALUES('CONSOLIDATED', 'Complete', 'HQYV5', 'Claim Lines have been consolidated', 'Claim');
insert into Flag values('DUP', 'Filtered', 'HQYV5', 'Claim is a duplicate of another Claim', 'Claim');


--Consolidated Claim
INSERT INTO Flag VALUES('OLD', 'Filtered', 'HQYV5', 'Claim is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('INVGRP', 'Manual', 'HQYV5', 'Employer/Group is missing in Eligibility Filter', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Manual', 'HQYV5', 'Employee does not have a plan for Substantiation', 'ConsolidatedClaim');
--INSERT INTO Flag VALUES('NOTNEW', 'Manual', 'HQYV5', 'Claim is either an adjustment, or has a net negative amount', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('ONLYCOPAY', 'Filtered', 'HQYV5', 'Claim has only Copay', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('TOBEMATCHED', 'Pending', 'HQYV5', 'Claim yet to be successfully matched with Transaction(s)', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('MATCHED', 'Complete', 'HQYV5', 'Claim successfully matched with one or more Transaction(s)', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('LOCKED', 'Filtered', 'HQYV5', 'Claim Finalized by TPA', 'ConsolidatedClaim');
----
INSERT INTO Flag VALUES('XINVGRP', 'Filtered', 'HQYV5', 'Claim with Employer/Group is missing in Eligibility Filter is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'HQYV5', 'Claim where Employee does not have a plan for Substantiation is now past Plan End', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XMATCHED', 'Pending', 'HQYV5', 'Claim partially matched with one or more Transaction(s) is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XTOBEMATCHED', 'Pending', 'HQYV5', 'Claim yet to be successfully matched with Transaction(s)  is now past Plan End', 'ConsolidatedClaim');
----
INSERT INTO Flag VALUES('XXMATCHED', 'Filtered', 'HQYV5', 'Claim partially matched with one or more Transaction(s) is now not Eligible', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XXTOBEMATCHED', 'Filtered', 'HQYV5', 'Claim yet to be successfully matched with Transaction(s) is now not Eligible', 'ConsolidatedClaim');


--Debit Card Transaction
INSERT INTO Flag VALUES('OLDTRAN', 'Filtered', 'HQYV5', 'Transaction is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('DUP', 'Filtered', 'HQYV5', 'Is a duplicate of another Transaction', 'Transaction');
INSERT INTO Flag VALUES('INVGRP','Filtered', 'HQYV5', 'Employer/Group is missing in Eligibility Filter', 'Transaction')
--INSERT INTO Flag VALUES('OTC', 'Filtered', 'HQYV5', 'Is an over-the-counter Transaction', 'Transaction');
INSERT INTO Flag VALUES('INELIGCHNL', 'Filtered', 'HQYV5', 'Is not an eligible Channel', 'Transaction');
INSERT INTO Flag VALUES('INVCHNL', 'Filtered', 'HQYV5', 'Is not a valid Channel', 'Transaction');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Filtered', 'HQYV5', 'Transaction date outside of plan year', 'Transaction');
INSERT INTO Flag VALUES('LOCKED', 'Filtered', 'HQYV5', 'Transaction Substantiated by TPA', 'Transaction');


INSERT INTO Flag VALUES('TOBESUBSTANTIATED', 'Pending', 'HQYV5', 'Transaction not considered for Substantiation', 'Transaction');
INSERT INTO Flag VALUES('NOCLAIMS', 'Pending', 'HQYV5', 'There are no unmatched claims for this ParticipantSSN', 'Transaction');
INSERT INTO Flag VALUES('NOMATCH', 'Pending', 'HQYV5', 'Transaction could not be Substantiated', 'Transaction');


INSERT INTO Flag VALUES('TPASUBSTANT', 'Filtered', 'HQYV5', 'Transaction substantiated by TPA', 'Transaction');
INSERT INTO Flag VALUES('CXCSUBSTANT', 'Complete', 'HQYV5', 'Transaction substantiated by CXC', 'Transaction');

----
INSERT INTO Flag VALUES('XINVGRP','Filtered', 'HQYV5', 'Transaction with Employer/Group missing in Eligibility Filter is now past Plan End', 'Transaction')
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'HQYV5', 'Transaction where Employee does not have a plan is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XNOCLAIMS', 'Pending', 'HQYV5', 'Transaction with no claims is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('XNOMATCH', 'Pending', 'HQYV5', 'Transaction which could not be Substantiated is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('XCXCSUBSTANT', 'Complete', 'HQYV5', 'Transaction substantiated by CXC is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XXNOCLAIMS', 'Filtered', 'HQYV5', 'Transaction with no claims is now not Eligible', 'Transaction');
INSERT INTO Flag VALUES('XXNOMATCH', 'Filtered', 'HQYV5', 'Transaction which could not be Substantiated is now not Eligible', 'Transaction');
---
--Substantiation Transaction
INSERT INTO Flag VALUES('TBD', 'Pending', 'HQYV5', 'Subtantiated Transaction not sent to TPA yet', 'SubstantiatedTrans');
INSERT INTO Flag VALUES('Y', 'Complete', 'HQYV5', 'Subtantiated Transaction sent to TPA', 'SubstantiatedTrans');




--Finalized Consolidated Claim
--INSERT INTO Flag VALUES('TBD', 'Pending', 'HQYV5', 'Finalized Claim has not yet been processed', 'FinalizedClaim');
INSERT INTO Flag VALUES('DUPLICATE', 'Filtered', 'HQYV5', 'Finalized Claim is a duplicate', 'FinalizedClaim');
INSERT INTO Flag VALUES('MISSING', 'Pending', 'HQYV5', 'Finalized Claim is missing', 'FinalizedClaim');
INSERT INTO Flag VALUES('INELIGIBLE', 'Filtered', 'HQYV5', 'Finalized Claim is not an eligible Claim', 'FinalizedClaim');  
INSERT INTO Flag VALUES('XINELIGIBLE', 'Filtered', 'HQYV5', 'Finalized Claim is a PlanEnded Claim', 'FinalizedClaim');  
INSERT INTO Flag VALUES('FLAGGED', 'Filtered', 'HQYV5', 'Finalized Claim is flagged Claim', 'FinalizedClaim');
INSERT INTO Flag VALUES('MULTIPLE','Manual', 'HQYV5', 'Finalized Claim has multiple consolidations', 'FinalizedClaim')
--INSERT INTO Flag VALUES('ALREADYLOCKED','Filtered', 'HQYV5', 'Finalized Claim is Locked', 'FinalizedClaim')
INSERT INTO Flag VALUES('Y','Complete', 'HQYV5', 'Finalized Claim is Locked', 'FinalizedClaim')



--Finalized Transaction
--INSERT INTO Flag VALUES('TBD', 'Pending', 'HQYV5', 'Finalized Transaction has not yet been processed', 'FinalizedTrans');
INSERT INTO Flag VALUES('DUPLICATE', 'Filtered', 'HQYV5', 'Finalized Transaction is a duplicate', 'FinalizedTrans');
INSERT INTO Flag VALUES('MISSING', 'Pending', 'HQYV5', 'Finalized Transaction is missing', 'FinalizedTrans');
INSERT INTO Flag VALUES('INELIGIBLE', 'Filtered', 'HQYV5', 'Finalized Transaction is not an eligible Transaction', 'FinalizedTrans'); 
INSERT INTO Flag VALUES('XINELIGIBLE', 'Filtered', 'HQYV5', 'Finalized Transaction is a PlanEnded Transaction', 'FinalizedTrans');  
INSERT INTO Flag VALUES('FLAGGED', 'Filtered', 'HQYV5', 'Finalized Transaction is flagged Transaction', 'FinalizedTrans');
--INSERT INTO Flag VALUES('ALREADYLOCKED','Filtered', 'HQYV5', 'Finalized Transaction is Locked', 'F
