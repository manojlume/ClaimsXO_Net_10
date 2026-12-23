
--Metadata for PayFlex Eligibility insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('PayFlexEligibilityFilter','Eligibility','PayFlexEligibilityFilter');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','SubscriberMiddleName','ParticipantMiddleInitial');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','GracePeriodEndDate','GracePeriodEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','RunOutDate','RunOutDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','SubscriberSSN','ParticipantSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','SubscriberLastName' ,'ParticipantLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','SubscriberId','ParticipantId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','SubscriberFirstName','ParticipantFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','EIN' ,'Employer');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','BenefitEffectiveDate','CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','BenefitTermDate','CoverageEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','PlanStartDate','PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','PlanEndDate','PlanEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','TPASubscriberId','CUMBID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexEligibilityFilter','UserDefined1','DebitCardSubstantiation');



INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_EligibilityFilterIns', N'PayFlex_EligibilityFilterIns', N'PayFlex', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'PayFlex_EligibilityFilterIns', N'PayFlex_EligibilityFilterIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_EligibilityFilterIns', N'PayFlex_EligibilityFilterIns', N'PULL', 1, N'ftp\PayFlex\tocxc\xofilter', N'staging\PayFlex\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_ELI_*.PSV', null, 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_EligibilityFilterIns', N'PayFlex_EligibilityFilterIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_EligibilityFilterIns', N'PayFlex_EligibilityFilterIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\PayFlex\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'EligibilityFilter_schema.xml', 'PayFlex', null, 'PayFlexEligibilityFilter');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_EligibilityFilterIns', N'PayFlex_EligibilityFilterIns', N'ARCHIVE', 4, N'staging\PayFlex\in\xofilter', N'archive\PayFlex\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_ELI_*.PSV', null, 'PayFlex', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'PayFlex_EligibilityFilterIns', N'PayFlex_EligibilityFilterIns', N'Y', N'Y');


--PayFLex GroupMap insert 
insert into CXCMapMaster (MapId, TableName, MapType) Values('PayFlexGroupMap','Groupmap','PayFlexGroupMap');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexGroupMap','CarrierId','CarrierId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexGroupMap','EIN','EIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexGroupMap','GroupId','GroupId');
 

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_GroupMapIns', N'PayFlex_GroupMapIns', N'PayFlex', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'PayFlex_GroupMapIns', N'PayFlex_GroupMapIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_GroupMapIns', N'PayFlex_GroupMapIns', N'PULL', 1, N'ftp\PayFlex\tocxc\mapping', N'staging\PayFlex\in\mapping', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_GroupMapping_*.PSV', null, 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_GroupMapIns', N'PayFlex_GroupMapIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'GROUP_MAP', null, 'PayFlex', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_GroupMapIns', N'PayFlex_GroupMapIns', N'INSERT_GROUP_MAP', 3, N'staging\PayFlex\in\mapping', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'PayFlex_GroupMap_schema.xml', 'PayFlex', null, 'PayFlexGroupMap');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_GroupMapIns', N'PayFlex_GroupMapIns', N'ARCHIVE', 4, N'staging\PayFlex\in\mapping', N'archive\PayFlex\in\mapping', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_GroupMapping_*.PSV', null, 'PayFlex', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'PayFlex_GroupMapIns', N'PayFlex_GroupMapIns', N'Y', N'Y');


--PayFlex debit card transaction
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'PayFlexTransaction', N'Transaction', N'PayFlexTransaction')

INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'TPATransactionId', N'TransactionId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ServiceDate', N'ServiceDate')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'TransactionDate', N'TransactionDate')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'Amt', N'Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ProviderName', N'ProviderName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ParticipantSSN', N'ParticipantSSN')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ParticipantId', N'ParticipantId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ParticipantFirstName', N'ParticipantFirstName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ParticipantMiddleName', N'ParticipantMiddleInitial')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ParticipantLastName', N'ParticipantLastName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'EIN', N'EmployerId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'EmployerName', N'EmployerName')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'TPAParentTransactionId', N'ClaimId')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES (N'PayFlexTransaction', N'ChannelCode', N'Channel')

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_TransactionIns', N'PayFlex_TransactionIns', N'PayFlex', N'Y', CAST(N'2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) VALUES (N'PayFlex_TransactionIns', N'PayFlex_TransactionIns', CAST(N'2010-05-12 17:00:00.000' AS DateTime), 3, N'N', N'0,1,2,3,4,5,6')

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'PayFlex_TransactionIns', N'PayFlex_TransactionIns', N'PULL', 1, N'ftp\PayFlex\toCXC\transactions', N'staging\PayFlex\in\transactions', CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'PF_TRA_*.psv', NULL, N'PayFlex', NULL, NULL, NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'PayFlex_TransactionIns', N'PayFlex_TransactionIns', N'INSERT_TRANSACTION', 2, N'staging\PayFlex\in\transactions', NULL, CAST(N'00:01:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, N'PayFlex_Transaction_Schema.xml', N'PayFlex', NULL, N'PayFlexTransaction', NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'PayFlex_TransactionIns', N'PayFlex_TransactionIns', N'ARCHIVE', 3, N'staging\PayFlex\in\transactions', N'archive\PayFlex\in\transactions', CAST(N'00:02:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'PF_TRA_*.psv', NULL, N'PayFlex', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES (N'PayFlex_TransactionIns', N'PayFlex_TransactionIns', N'Y', N'Y')



--PayFlex Check Duplicate Transactions

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_CheckDuplicateTransaction', 'PayFlex_CheckDuplicateTransaction', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlex_CheckDuplicateTransaction','PayFlex_CheckDuplicateTransaction',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateTransaction', 'PayFlex_CheckDuplicateTransaction', 'CHECK_DUPLICATE_TRANSACTION', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', null, null, null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayFlex_CheckDuplicateTransaction','PayFlex_CheckDuplicateTransaction','Y','Y');



-- Validate debit card transaction
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_TransactionProc', 'PayFlex_TransactionProc', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlex_TransactionProc','PayFlex_TransactionProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlex_TransactionProc', 'PayFlex_TransactionProc', 'VALIDATE_TRANSACTION', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayFlex_TransactionProc','PayFlex_TransactionProc','Y','Y');





-- Process PayFlex Substantiation Feed  
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayFlex_SubstantiationProc', 'PayFlex_SubstantiationProc', 'PULL', 1, 'ftp\PayFlex\toCXC\transactions', 'staging\PayFlex\in\transactions', CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, 'PF_PFSUBstantiatedClaims_*.psv', NULL, 'PayFlex', NULL, NULL, NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayFlex_SubstantiationProc', 'PayFlex_SubstantiationProc', 'PROCESS_SUBSTANTIATED_TRANSACTION', 2, 'staging\PayFlex\in\transactions', NULL, CAST(N'00:01:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, 'PayFlex_Substantiation_Schema.xml', 'PayFlex', NULL, NULL, NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayFlex_SubstantiationProc', 'PayFlex_SubstantiationProc', 'ARCHIVE', 3, 'staging\PayFlex\in\transactions', 'archive\PayFlex\in\transactions', CAST(N'00:02:00' AS Time), CAST(N'00:15:00' AS Time), NULL, 'PF_PFSUBstantiatedClaims_*.psv', NULL, 'PayFlex', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('PayFlex_SubstantiationProc', 'PayFlex_SubstantiationProc', 'PayFlex', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('PayFlex_SubstantiationProc', 'PayFlex_SubstantiationProc', 'Y', 'Y')






-- Match Claims with Transactions
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_ClaimMatch', N'PayFlex_ClaimMatch', N'PayFlex', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'PayFlex_ClaimMatch', N'PayFlex_ClaimMatch', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES (N'PayFlex_ClaimMatch', N'PayFlex_ClaimMatch', N'MATCH_CLAIM', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'PayFlex', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'PayFlex_ClaimMatch', N'PayFlex_ClaimMatch', N'Y', N'Y');




----- Generate Transaction file for Substantiated Transactions
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('PayFlexSubstantiatedTransactionGen', 'SubstantiatedTransaction', 'PayFlexSubstantiatedTransactionGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('PayFlexSubstantiatedTransactionGen','TransactionType','TransactionType');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('PayFlexSubstantiatedTransactionGen','TPAParentTransactionId','ClaimId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('PayFlexSubstantiatedTransactionGen','TPATransactionId','TransactionID');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('PayFlexSubstantiatedTransactionGen','NoteDetails','NoteDetails');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('PayFlex_Substantiated_TransactionsGen', 'PayFlex_Substantiated_TransactionsGen', 'GEN_SUBSTANT_TRANSACTION', 1, NULL, 'staging\Payflex\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'PayFlex_Substantiated_Transaction_Gen_schema.xml', 'PayFlex', NULL, 'PayFlexSubstantiatedTransactionGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('PayFlex_Substantiated_TransactionsGen', 'PayFlex_Substantiated_TransactionsGen', 'PUSH', 2, 'staging\Payflex\out\transactions', 'ftp\Payflex\fromcxc\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PF_MAT_*.psv',NULL, 'PayFlex', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('PayFlex_Substantiated_TransactionsGen', 'PayFlex_Substantiated_TransactionsGen', 'ARCHIVE', 3, 'staging\Payflex\out\transactions', 'archive\PayFlex\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PF_MAT_*.psv',NULL, 'PayFlex', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('PayFlex_Substantiated_TransactionsGen','PayFlex_Substantiated_TransactionsGen','Y','Y');




-----Generate Transaction Substantiation Audit Report----
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'PayFlexTransactions_Audit', N'PayFlexTransactions_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


insert [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
values (N'PayFlexTransactions_Audit', N'PayFlexTransactions_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'PayFlexTransactions_Audit', N'PayFlexTransactions_Audit', N'CXCTRANSACTIONAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'PayFlex', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'PayFlexTransactions_Audit', N'PayFlexTransactions_Audit', N'Y', N'Y')

--PayFlex Check Duplicate Claims

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlex_CheckDuplicateClaim','PayFlex_CheckDuplicateClaim',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 1, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'DELDEN', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 2, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'HCSC', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 3, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'Aetna', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 4, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'HBCBS', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 5, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'BCBSKC', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 6, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'BCBS', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 7, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'EYEMED', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 8, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'Kaiser', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 9, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'UHC', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 10, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'UPMC', null, null);    


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayFlex_CheckDuplicateClaim','PayFlex_CheckDuplicateClaim','Y','Y');



--PayFlex claim validation
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayFlex_ClaimProc', 'PayFlex_ClaimProc', 'VALIDATE_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'PayFlex', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('PayFlex_ClaimProc', 'PayFlex_ClaimProc', 'PayFlex', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('PayFlex_ClaimProc', 'PayFlex_ClaimProc', 'Y', 'Y')




--PayFlex claim Aggregation
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_ClaimAgg', 'PayFlex_ClaimAgg', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlex_ClaimAgg','PayFlex_ClaimAgg',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlex_ClaimAgg', 'PayFlex_ClaimAgg', 'Agg_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayFlex_ClaimAgg','PayFlex_ClaimAgg','Y','Y');




-- Insert Consolidate claim.
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_Consolidated_ClaimIns', 'PayFlex_Consolidated_ClaimIns', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
VALUES ('PayFlex_Consolidated_ClaimIns','PayFlex_Consolidated_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlex_Consolidated_ClaimIns', 'PayFlex_Consolidated_ClaimIns', 'CONSOLIDATE_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayFlex_Consolidated_ClaimIns','PayFlex_Consolidated_ClaimIns','Y','Y');




-- Validate Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayFlex_ConsolidatedClaimProc', 'PayFlex_ConsolidatedClaimProc', 'VALIDATE_CONSOLIDATED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'PayFlex', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('PayFlex_ConsolidatedClaimProc', 'PayFlex_ConsolidatedClaimProc', 'PayFlex', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('PayFlex_ConsolidatedClaimProc', 'PayFlex_ConsolidatedClaimProc', 'Y', 'Y')




----- Generate Manual Claim file for PayFlex 
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'PayFlexManualClaimGen', N'Claim', N'PayFlexManualClaimGen');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'Status','Reason');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'CrossoverDateStr', 'CrossoverDate'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'XOFileName', 'XOFileName'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'ServiceFrom', 'ServiceFrom');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'CarrierId','CarrierId');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'Channel','Channel');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'EIN','EIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'ClaimNumber','ClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'ReimbursementType','ReimbursementType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'ParticipantSSN','ParticipantSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'ParticipantFirstName','ParticipantFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'ParticipantLastName','ParticipantLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'PatientFirstName', 'PatientFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'PatientLastName', 'PatientLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'ProviderName', 'ProviderName'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'Copay', 'Copay'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'Deductible', 'Deductible'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'Coins', 'Coins'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualClaimGen', 'OtherPR', 'OtherPR'); 



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_ManualClaimGen', 'PayFlex_ManualClaimGen', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
VALUES ('PayFlex_ManualClaimGen','PayFlex_ManualClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('PayFlex_ManualClaimGen', 'PayFlex_ManualClaimGen', 'GEN_MANUALCLAIM', 1, NULL, 'staging\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'PayFlex_ManualClaim_schema.xml', 'PayFlex', null, 'PayFlexManualClaimGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('PayFlex_ManualClaimGen', 'PayFlex_ManualClaimGen', 'Push_Claim', 2, 'staging\PayFlex\out\manual', 'ftp\PayFlex\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PayFlex_MANUAL_*.csv', null,'PayFlex', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('PayFlex_ManualClaimGen', 'PayFlex_ManualClaimGen', 'CLAIMARCH', 3, 'staging\PayFlex\out\manual', 'archive\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PayFlex_MANUAL_*.csv', null, 'PayFlex', null, null, null);


INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES ('PayFlex_ManualClaimGen','PayFlex_ManualClaimGen','Y','Y');







--Generate PayFlex Manual Employee file
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES ('PayFlexManualEmployeeGen', 'Claim', 'PayFlexManualEmployeeGen');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualEmployeeGen', 'Status','Reason');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualEmployeeGen', 'ParticipantFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualEmployeeGen', 'ParticipantLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualEmployeeGen', 'ParticipantSSN','EmployeeSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualEmployeeGen', 'EIN','EmployerId');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('PayFlexManualEmployeeGen', 'CarrierId','Carrier');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_ManualEmployeeGen', 'PayFlex_ManualEmployeeGen', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlex_ManualEmployeeGen','PayFlex_ManualEmployeeGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('PayFlex_ManualEmployeeGen', 'PayFlex_ManualEmployeeGen', 'GEN_MANUALEMPLOYEE', 1, NULL, 'staging\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'PayFlexManualEmployee_schema.xml', 'PayFlex', null, 'PayFlexManualEmployeeGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('PayFlex_ManualEmployeeGen', 'PayFlex_ManualEmployeeGen', 'Push_Claim', 2, 'staging\PayFlex\out\manual', 'ftp\PayFlex\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PF_MANUAL_EMPLOYEE_*.csv', null,'PayFlex', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('PayFlex_ManualEmployeeGen', 'PayFlex_ManualEmployeeGen', 'CLAIMARCH', 3, 'staging\PayFlex\out\manual', 'archive\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PF_MANUAL_EMPLOYEE_*.csv', null, 'PayFlex', null, null, null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES ('PayFlex_ManualEmployeeGen','PayFlex_ManualEmployeeGen','Y','Y');






-----Generate Claims Audit Report
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'PayFlexClaims_Audit', N'PayFlexClaims_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


insert [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
values (N'PayFlexClaims_Audit', N'PayFlexClaims_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'PayFlexClaims_Audit', N'PayFlexClaims_Audit', N'CXCCLAIMAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'PayFlex', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'PayFlexClaims_Audit', N'PayFlexClaims_Audit', N'Y', N'Y')






--PayFlex Manual Employee Gen for Reprocessing
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_RManualEmployeeGen', 'PayFlex_RManualEmployeeGen', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlex_RManualEmployeeGen','PayFlex_RManualEmployeeGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('PayFlex_RManualEmployeeGen', 'PayFlex_RManualEmployeeGen', 'GEN_MANUALEMPLOYEE_REPROCESS', 1, NULL, 'staging\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'PayFlexManualEmployee_schema.xml', 'PayFlex', null, 'PayFlexManualEmployeeGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('PayFlex_RManualEmployeeGen', 'PayFlex_RManualEmployeeGen', 'Push_Claim', 2, 'staging\PayFlex\out\manual', 'ftp\PayFlex\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PF_REPROCESS_MANUAL_EMPLOYEE_*.csv', null,'PayFlex', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('PayFlex_RManualEmployeeGen', 'PayFlex_RManualEmployeeGen', 'CLAIMARCH', 3, 'staging\PayFlex\out\manual', 'archive\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PF_REPROCESS_MANUAL_EMPLOYEE_*.csv', null, 'PayFlex', null, null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayFlex_RManualEmployeeGen','PayFlex_RManualEmployeeGen','Y','Y');






-----Generate Claims Audit Report during Reprocess
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'PayFlexClaims_RAudit', N'PayFlexClaims_RAudit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)

insert [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
values (N'PayFlexClaims_RAudit', N'PayFlexClaims_RAudit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'PayFlexClaims_RAudit', N'PayFlexClaims_RAudit', N'CXCCLAIMAUDIT_REPROCESS', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'PayFlex', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'PayFlexClaims_RAudit', N'PayFlexClaims_RAudit', N'Y', N'Y')




--Aetna Traditional Claim insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('PayFlexAetnaTradClaimsInsert','Claim','PayFlexAetnaTradClaimsInsert');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','AdjustmentType','ADJMNT-IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','AmtCharged','CLAIM-TOTAL-SUBMITTED-EXPENSES');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','AmtPaid','CLAIM-TOTAL-PAID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ClaimNumber','ACAS-CLAIM-NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ClaimRecordNum' ,'ACAS-CLAIM-SEGMENT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','EmployeeFirstName','CLAIM-FIRST-NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','EmployeeLastName','CLAIM-LAST-NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','EIN' ,'PAYFLEX-CUSTOMER-NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','InNetwork','PAR-IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','PatientFirstName','CLAIM-CLAIMANT-NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','PatientId','ACAS-DEPENDENT-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','PayorId','PAYFLEX-SUBSCRIBER-SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderAddress1','ACAS-BILL-PROV-ADDR-LN1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderAddress2','ACAS-BILL-PROV-ADDR-LN2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderCity','ACAS-BILL-PROV-CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderId','ACAS-BILL-PROV-TAX-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderName','ACAS-PROV-TIN-NAME-FIRST');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderNum','ACAS-BILL-PROV-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderState','ACAS-BILL-PROV-STATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ProviderZip','ACAS-BILL-PROV-ZIP');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','RenderingProviderFirstName','ACAS-PRV-FRST-NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','RenderingProviderLastName','ACAS-PRV-LAST-NM');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ServiceFrom' ,'CLAIM-RECEIVED-DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ServiceTypeCode','CLAIM-TYPE-OF-SERVICE-CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','SubscriberId','CL-PA-ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','TotalPatientLiability','ACAS-PATIENT-RESP-AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','UserDefined1','RCLAIM-FSA-IND');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','ReimbursementDate','CLAIM-ECI-DATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexAetnaTradClaimsInsert','DivisionId','CLAIM-ACCT-CONTROL-NUMBER');





INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlexAetTrad_ClaimIns', 'PayFlexAetTrad_ClaimIns', 'Aetna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlexAetTrad_ClaimIns','PayFlexAetTrad_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexAetTrad_ClaimIns', 'PayFlexAetTrad_ClaimIns', 'PULL', 1, 'ftp\PayFlex\tocxc\claims\Aetna', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_AetTrad_*.txt', null, 'PayFlex', 'Aetna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexAetTrad_ClaimIns', 'PayFlexAetTrad_ClaimIns', 'INSERT_TRAD_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Aetna_Traditional_schema.xml', 'PayFlex', 'Aetna', 'PayFlexAetnaTradClaimsInsert');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexAetTrad_ClaimIns', 'PayFlexAetTrad_ClaimIns', 'CLAIMARCH', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_AetTrad_*.txt', null, 'PayFlex', 'Aetna', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayFlexAetTrad_ClaimIns','PayFlexAetTrad_ClaimIns','Y','Y');




-- Insert DeltaDental Claim.
insert into CXCMapMaster (MapId, TableName, MapType) Values('DeltaDentalClaimInsert','Claim','DeltaDentalClaimInsert');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','AdjClaimNumber','ORIGINAL_CLAIM_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','AdjustmentType','ADJUSTMENT_INDICATOR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','AmtAllowed','NEGOTIATED_RATE_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','AmtCharged','CHARGED_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','AmtPaid' ,'BENEFITS_PAID_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ClaimNumber' ,'CLAIM_NUMBER'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','UserDefined4','COINSURANCE_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','UserDefined2','COPAY_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','UserDefined3' ,'DEDUCTIBLE_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','EmployeeFirstName','MEMBER_FIRST_NAME');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','EmployeeMiddleName','MEMBER_MID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','EmployeeLastName','MEMBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','EmployerName' ,'GROUP_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','EIN','GROUP_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','TotalPatientLiability','PATIENT_RESPONSIBILITY_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','PatientFirstName','PATIENT_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','PatientId' ,'PATIENT_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','PatientDOB','PATIENT_DOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','PatientMiddleName','PATIENT_MID');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','PatientSuffix','PATIENT_SUFFIX');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','PayorId','MEMBER_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProcedureCode','PROCEDURE_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderAddress1' ,'PAYTO_ADDRESS_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderAddress2','PAYTO_ADDRESS_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderCity','PAYTO_CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderFirstName','PAYTO_PROVIDER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderId','PAYTO_PROVIDER_FTIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderLastName' ,'PAYTO_PROVIDER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderName','PAYTO_PROVIDER_FACILITY_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderNum','PAYTO_PROVIDER_ID_NPI');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ProviderState','PAYTO_STATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ReimbursementDate','ADJUDICTED');

--insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','RenderingProviderFirstName','PAYTO_PROVIDER_FIRST_NAME');
--insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','RenderingProviderLastName' ,'PAYTO_PROVIDER_LAST_NAME');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ServiceFrom' ,'BEGIN_DATE_OF_SERVICE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ServiceTo','END_DATE_OF_SERVICE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','ServiceTypeCode','CLAIM_TYPE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalClaimInsert','UserDefined1','PAYTO_PROVIDER_MID');


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_DeltaDental_ClaimIns', N'PayFlex_DeltaDental_ClaimIns', N'PayFlex', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'PayFlex_DeltaDental_ClaimIns', N'PayFlex_DeltaDental_ClaimIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_DeltaDental_ClaimIns', N'PayFlex_DeltaDental_ClaimIns', N'PULL', 1, N'ftp\PayFlex\toCXC\claims\DeltaDental', N'staging\PayFlex\in\claims', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_*DeltaDental_*.txt', null, 'PayFlex', 'DELDEN', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES (N'PayFlex_DeltaDental_ClaimIns', N'PayFlex_DeltaDental_ClaimIns', N'INSERT_CLAIM', 2, N'staging\PayFlex\in\claims', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'DeltaDental_ClaimRecord_schema.xml', 'PayFlex', 'DELDEN', 'DeltaDentalClaimInsert', 'D');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_DeltaDental_ClaimIns', N'PayFlex_DeltaDental_ClaimIns', N'ARCHIVE', 3, N'staging\PayFlex\in\claims', N'archive\PayFlex\in\claims', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_*DeltaDental_*.txt', null, 'PayFlex', 'DELDEN', null);


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'PayFlex_DeltaDental_ClaimIns', N'PayFlex_DeltaDental_ClaimIns', N'Y', N'Y');



-- Insert HCSC Claim
insert into CXCMapMaster values('HCSCClaimInsert','Claim','HCSCClaimInsert')

insert into CXCMap values('HCSCClaimInsert','AdjustmentType','FSA-Claim-Adj-IND')
insert into CXCMap values('HCSCClaimInsert','ClaimNumber','FSA-Claim-ID')
insert into CXCMap values('HCSCClaimInsert','AmtCharged','FSA-TOTAL-BILL-CHARGE')
insert into CXCMap values('HCSCClaimInsert','AmtPaid','FSA-TOTAL-BENE-PAID-AMT')
insert into CXCMap values('HCSCClaimInsert','ClaimRecordNum','FSA-RECORD-SEQ')
insert into CXCMap values('HCSCClaimInsert','UserDefined4','FSA-TOTAL-CLAIM-COINS')
insert into CXCMap values('HCSCClaimInsert','UserDefined2','FSA-TOTAL-CLAIM-COPAY')
insert into CXCMap values('HCSCClaimInsert','UserDefined3','FSA-Total-CLAIM-DEDUCTIBLE')
insert into CXCMap values('HCSCClaimInsert','EIN','FSA-GROUP')
insert into CXCMap values('HCSCClaimInsert','EmployeeFirstName','FSA-Subcriber-First-Name')
insert into CXCMap values('HCSCClaimInsert','EmployeeMiddleName','FSA-Subscriber-MI-Initial')
insert into CXCMap values('HCSCClaimInsert','EmployeeLastName','FSA-Subscriber-Last-NAME')
insert into CXCMap values('HCSCClaimInsert','GroupId',' FSA-GROUP')
insert into CXCMap values('HCSCClaimInsert','PatientFirstName','FSA-Patient-First-Name')
insert into CXCMap values('HCSCClaimInsert','PatientLastName','FSA-Patient-Last-NAME')
insert into CXCMap values('HCSCClaimInsert','PatientMiddleName','FSA-Patient-MI-Initial')
insert into CXCMap values('HCSCClaimInsert','PayorId','FSA-SSN')
insert into CXCMap values('HCSCClaimInsert','PlanId','FSA-GROUP-HSCC')
insert into CXCMap values('HCSCClaimInsert','ProviderAddress1','FSA-Provider-Address')
insert into CXCMap values('HCSCClaimInsert','ProviderCity','FSA-Provider-city')
insert into CXCMap values('HCSCClaimInsert','ProviderId','FSA-Provider-TAX-ID')
insert into CXCMap values('HCSCClaimInsert','ProviderName','FSA-Provider-name')
insert into CXCMap values('HCSCClaimInsert','ProviderNum','FSA-Provider-NPI')
insert into CXCMap values('HCSCClaimInsert','ProviderState','FSA-Provider-State')
insert into CXCMap values('HCSCClaimInsert','ProviderZip','FSA-Provider-Zip')
insert into CXCMap values('HCSCClaimInsert','ReimbursementDate','FSA-DISP-DATE')
insert into CXCMap values('HCSCClaimInsert','ServiceFrom','FSA-DT-SVC-FR')
insert into CXCMap values('HCSCClaimInsert','ServiceTo','FSA-DT-SVC-TO')
insert into CXCMap values('HCSCClaimInsert','ServiceTypeCode','FSA-COVERAGE-TYPE')
insert into CXCMap values('HCSCClaimInsert','SubscriberId','FSA-Subscriber-NO')
insert into CXCMap values('HCSCClaimInsert','TotalPatientLiability','FSA-Patient-Resp-AMT')
insert into CXCMap values('HCSCClaimInsert','UserDefined1','FSA-TPA-Number')

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayflexHCSC_ClaimIns', 'PayflexHCSC_ClaimIns', 'HCSC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayflexHCSC_ClaimIns','PayflexHCSC_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT [LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayflexHCSC_ClaimIns', 'PayflexHCSC_ClaimIns', 'PULL', 1, 'ftp\PayFlex\toCXC\claims\HCSC', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_*HCSC_*.txt', NULL, 'PayFlex', 'HCSC', NULL, NULL, NULL)

INSERT [LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayflexHCSC_ClaimIns', 'PayflexHCSC_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'HCSC_schema.xml', 'PayFlex', 'HCSC', 'HCSCClaimInsert', NULL, NULL)

INSERT [LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('PayflexHCSC_ClaimIns', 'PayflexHCSC_ClaimIns', 'ARCHIVE', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_*HCSC_*.txt', NULL, 'PayFlex', 'HCSC', NULL, NULL, NULL)

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('PayflexHCSC_ClaimIns','PayflexHCSC_ClaimIns','Y','Y');



-- Insert PayFlex Carrier Claim.
insert into CXCMapMaster (MapId, TableName, MapType) Values('PayFlexCarrierClaimInsert','Claim','PayFlexCarrierClaimInsert');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','AdjClaimNumber','ORIGINAL_CLAIM_NUMBER');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','AdjustmentType','ADJUSTMENT_INDICATOR');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','AmtAllowed','NEGOTIATED_RATE_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','AmtCharged','CHARGED_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','AmtPaid' ,'BENEFITS_PAID_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ClaimNumber' ,'CLAIM_NUMBER'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','CoIns','COINSURANCE_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','Copay','COPAY_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','Deductible' ,'DEDUCTIBLE_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','EmployeeFirstName','MEMBER_FIRST_NAME');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','EmployeeMiddleName','MEMBER_MID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','EmployeeLastName','MEMBER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','EmployerName' ,'GROUP_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','EIN','GROUP_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','TotalPatientLiability','PATIENT_RESPONSIBILITY_AMT');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','PatientFirstName','PATIENT_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','PatientId' ,'PATIENT_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','PatientDOB','PATIENT_DOB');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','PatientMiddleName','PATIENT_MID');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','PatientSuffix','PATIENT_SUFFIX');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','PayorId','MEMBER_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProcedureCode','PROCEDURE_CODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderAddress1' ,'BILLTO_ADDRESS_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderAddress2','BILLTO_ADDRESS_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderCity','BILLTO_CITY');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderFirstName','BILLTO_PROVIDER_FIRST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderId','BILLTO_PROVIDER_FTIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderLastName' ,'BILLTO_PROVIDER_LAST_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderName','BILLTO_PROVIDER_FACILITY_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderNum','BILLTO_PROVIDER_ID_NPI');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderState','BILLTO_STATE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ProviderZip','BILLTO_ZIPCODE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ReimbursementDate','ADJUDICTED');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ServiceFrom' ,'BEGIN_DATE_OF_SERVICE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ServiceTo','END_DATE_OF_SERVICE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','ServiceTypeCode','CLAIM_TYPE');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','UserDefined1','BILLTO_PROVIDER_MID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','CarrierId','PAYER_NAME');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('PayFlexCarrierClaimInsert','Program','TRADING_PARTNER_CODE');


-- Insert PayFlex Carrier Claim.

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'PayFlex_Carrier_ClaimIns', N'PayFlex_Carrier_ClaimIns', N'PayFlex', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'PayFlex_Carrier_ClaimIns', N'PayFlex_Carrier_ClaimIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_Carrier_ClaimIns', N'PayFlex_Carrier_ClaimIns', N'PULL', 1, N'ftp\PayFlex\toCXC\claims\PayFlex', N'staging\PayFlex\in\claims', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_*PayFlex_*.psv', null, 'PayFlex', 'OtherCarriers', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES (N'PayFlex_Carrier_ClaimIns', N'PayFlex_Carrier_ClaimIns', N'INSERT_CLAIM', 2, N'staging\PayFlex\in\claims', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'PayFlexCarrier_ClaimRecord_schema.xml', 'PayFlex', 'OtherCarriers', 'PayFlexCarrierClaimInsert', null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'PayFlex_Carrier_ClaimIns', N'PayFlex_Carrier_ClaimIns', N'ARCHIVE', 3, N'staging\PayFlex\in\claims', N'archive\PayFlex\in\claims', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'PF_*PayFlex_*.psv', null, 'PayFlex', 'OtherCarriers', null);


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'PayFlex_Carrier_ClaimIns', N'PayFlex_Carrier_ClaimIns', N'Y', N'Y');





-- Processed Flags
--Claim
insert into Flag values('NOPART', 'Filtered', 'PayFlex', 'Participant SSN is missing in Claim', 'Claim');
insert into Flag values('ZEROAMT', 'Filtered', 'PayFlex', 'Copay, Deductible and Coins are all zero', 'Claim');
insert into Flag values('DUP', 'Filtered', 'PayFlex', 'Claim is a duplicate of another Claim', 'Claim');
insert into Flag values('ADJ', 'Filtered', 'PayFlex', 'Claim is an Adjustment of another Claim', 'Claim');
insert into Flag values('NEG', 'Filtered', 'PayFlex', 'Claim is a Reversal of another Claim', 'Claim');
insert into Flag values('TBD', 'Pending', 'PayFlex', 'Claim is being processed', 'Claim');
INSERT INTO Flag VALUES('CONSOLIDATED', 'Complete', 'PayFlex', 'Claim Lines have been consolidated', 'Claim');


--Consolidated Claim
INSERT INTO Flag VALUES('OLD', 'Filtered', 'PayFlex', 'ServiceDate of Claim is earlier than Substantiation start', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('INVGRP', 'Manual', 'PayFlex', 'Employer/Group is missing in Eligibility Filter', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Manual', 'PayFlex', 'Employee does not have a plan for Substantiation', 'ConsolidatedClaim');
--INSERT INTO Flag VALUES('NOTNEW', 'Manual', 'PayFlex', 'Claim is either an adjustment, or has a net negative amount', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('ONLYCOPAY', 'Filtered', 'PayFlex', 'Claim has only Copay', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('TOBEMATCHED', 'Pending', 'PayFlex', 'Claim yet to be successfully matched with Transaction(s)', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('MATCHED', 'Complete', 'PayFlex', 'Claim successfully matched with one or more Transaction(s)', 'ConsolidatedClaim');


--Debit Card Transaction
INSERT INTO Flag VALUES('OLDTRAN', 'Filtered', 'PayFlex', 'ServiceDate of Transaction is earlier than Substantiation start', 'Transaction');
INSERT INTO Flag VALUES('DUP', 'Filtered', 'PayFlex', 'Is a duplicate of another Transaction', 'Transaction');
INSERT INTO Flag VALUES('INVGRP','Filtered', 'PayFlex', 'Employer/Group is missing in Eligibility Filter', 'Transaction')
--INSERT INTO Flag VALUES('OTC', 'Filtered', 'PayFlex', 'Is an over-the-counter Transaction', 'Transaction');
INSERT INTO Flag VALUES('INELIGCHNL', 'Filtered', 'PayFlex', 'Is not an eligible Channel', 'Transaction');
INSERT INTO Flag VALUES('INVCHNL', 'Filtered', 'PayFlex', 'Is not a valid Channel', 'Transaction');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Filtered', 'PayFlex', 'Transaction date outside of plan year', 'Transaction');



INSERT INTO Flag VALUES('TOBESUBSTANTIATED', 'Pending', 'PayFlex', 'Transaction not considered for Substantiation', 'Transaction');
INSERT INTO Flag VALUES('NOCLAIMS', 'Pending', 'PayFlex', 'There are no unmatched claims for this ParticipantSSN', 'Transaction');
INSERT INTO Flag VALUES('NOMATCH', 'Pending', 'PayFlex', 'Transaction could not be Substantiated', 'Transaction');


INSERT INTO Flag VALUES('TPASUBSTANT', 'Complete', 'PayFlex', 'Transaction substantiated by TPA', 'Transaction');
INSERT INTO Flag VALUES('CXCSUBSTANT', 'Complete', 'PayFlex', 'Transaction substantiated by CXC', 'Transaction');


--Substantiation Transaction
INSERT INTO Flag VALUES('TBD', 'Pending', 'PayFlex', 'Subtantiated Transaction not sent to TPA yet', 'SubstantiatedTrans');
INSERT INTO Flag VALUES('Y', 'Complete', 'PayFlex', 'Subtantiated Transaction sent to TPA', 'SubstantiatedTrans');




