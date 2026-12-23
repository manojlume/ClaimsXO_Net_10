
insert into CXCMapMaster (MapId, TableName, MapType) Values('ClarityTransaction','Claim','ClarityTransaction');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','TPATransactionId','Settlement_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','ServiceDate','Effective_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','Amt','Eligible_Amt');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','ProviderName','Merchant_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','ParticipantSSN','Employee_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','EIN','Employer_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','TPAStatus','Transaction_Status');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','AccountType','Account_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','Division','Division');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','TransactionDate','Transaction_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTransaction','UserDefined2','Original_Transaction_Amt');



INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Clarity_TransactionIns', N'Clarity_TransactionIns', N'Clarity', N'Y', CAST(N'2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) VALUES (N'Clarity_TransactionIns', N'Clarity_TransactionIns', CAST(N'2010-05-12 17:00:00.000' AS DateTime), 3, N'N', N'0,1,2,3,4,5,6')

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'Clarity_TransactionIns', N'Clarity_TransactionIns', N'PULL', 1, N'ftp\Clarity\toCXC\transactions', N'staging\Clarity\in\transactions', CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'Clarity_CXC_Transactions_*.csv', NULL, N'Clarity', NULL, NULL, NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'Clarity_TransactionIns', N'Clarity_TransactionIns', N'INSERT_TRANSACTION', 2, N'staging\Clarity\in\transactions', NULL, CAST(N'00:01:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, N'Clarity_Transaction_schema.xml', N'Clarity', NULL, N'ClarityTransaction', NULL, NULL)

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES (N'Clarity_TransactionIns', N'Clarity_TransactionIns', N'ARCHIVE', 3, N'staging\Clarity\in\transactions', N'archive\Clarity\in\transactions', CAST(N'00:02:00' AS Time), CAST(N'00:15:00' AS Time), NULL, N'Clarity_CXC_Transactions_*.csv', NULL, N'Clarity', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES (N'Clarity_TransactionIns', N'Clarity_TransactionIns', N'Y', N'Y')

