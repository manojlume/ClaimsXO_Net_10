-- Reset XXOut Consolidated Claims & Transactions
INSERT INTO FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES('Clarity_XXReset','Clarity_XXReset','Clarity','Y','2009-12-31 00:00:00.000',NULL)
 
INSERT INTO LifeCycle 
values('Clarity_XXReset','Clarity_XXReset','RESET_XXOUT_CONSOLIDATED_CLAIM',1,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'Clarity',NULL,NULL,NULL,NULL,NULL)

INSERT INTO LifeCycle 
VALUES('Clarity_XXReset','Clarity_XXReset','RESET_XXOUT_TRANSACTION',2,NULL,NULL,'00:00:00.0000000','00:15:00.0000000',NULL,NULL,NULL,'Clarity',NULL,NULL,NULL,NULL,NULL)


INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES('Clarity_XXReset','Clarity_XXReset','Y','Y')



--Clarity claim validation
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('Clarity_ClaimProc', 'Clarity_ClaimProc', 'VALIDATE_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'Clarity', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('Clarity_ClaimProc', 'Clarity_ClaimProc', 'Clarity', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('Clarity_ClaimProc', 'Clarity_ClaimProc', 'Y', 'Y')



--Clarity claim Aggregation
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_ClaimAgg', 'Clarity_ClaimAgg', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_ClaimAgg', 'Clarity_ClaimAgg', 'Agg_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Clarity', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Clarity_ClaimAgg','Clarity_ClaimAgg','Y','Y');



-- Validate Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('Clarity_ConsolidatedClaimProc', 'Clarity_ConsolidatedClaimProc', 'VALIDATE_CONSOLIDATED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'Clarity', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('Clarity_ConsolidatedClaimProc', 'Clarity_ConsolidatedClaimProc', 'Clarity', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) VALUES ('Clarity_ConsolidatedClaimProc', 'Clarity_ConsolidatedClaimProc', 'Y', 'Y')



--Generate Clarity Manual Employee file
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES ('ClarityManualEmployeeGen', 'Claim', 'ClarityManualEmployeeGen');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ClarityManualEmployeeGen', 'Status','Reason');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ClarityManualEmployeeGen', 'ParticipantFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ClarityManualEmployeeGen', 'ParticipantLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ClarityManualEmployeeGen', 'ParticipantSSN','EmployeeSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ClarityManualEmployeeGen', 'EIN','EmployerId');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) VALUES('ClarityManualEmployeeGen', 'CarrierId','Carrier');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_ManualEmployeeGen', 'Clarity_ManualEmployeeGen', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Clarity_ManualEmployeeGen', 'Clarity_ManualEmployeeGen', 'GEN_MANUALEMPLOYEE', 1, NULL, 'staging\Clarity\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'Clarity_ManualEmployee_schema.xml', 'Clarity', null, 'ClarityManualEmployeeGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Clarity_ManualEmployeeGen', 'Clarity_ManualEmployeeGen', 'Push_Claim', 2, 'staging\Clarity\out\manual', 'ftp\Clarity\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Clarity_MANUAL_EMPLOYEE_*.csv', null,'Clarity', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('Clarity_ManualEmployeeGen', 'Clarity_ManualEmployeeGen', 'CLAIMARCH', 3, 'staging\Clarity\out\manual', 'archive\Clarity\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Clarity_MANUAL_EMPLOYEE_*.csv', null, 'Clarity', null, null, null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
VALUES ('Clarity_ManualEmployeeGen','Clarity_ManualEmployeeGen','Y','Y');



-----Generate Claims Audit Report
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'ClarityClaims_Audit', N'ClarityClaims_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)
 
insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'ClarityClaims_Audit', N'ClarityClaims_Audit', N'CXCCLAIMAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'Clarity', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'ClarityClaims_Audit', N'ClarityClaims_Audit', N'Y', N'Y')


 
 -- Validate debit card transaction
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_TransactionProc', 'Clarity_TransactionProc', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_TransactionProc', 'Clarity_TransactionProc', 'VALIDATE_TRANSACTION', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Clarity', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Clarity_TransactionProc','Clarity_TransactionProc','Y','Y');



-- Match Claims with Transactions
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Clarity_ClaimMatch', N'Clarity_ClaimMatch', N'Clarity', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES (N'Clarity_ClaimMatch', N'Clarity_ClaimMatch', N'MATCH_CLAIM', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'Clarity', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Clarity_ClaimMatch', N'Clarity_ClaimMatch', N'Y', N'Y');



----- Generate Transaction file for Substantiated Transactions
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('ClaritySubstantiatedTransactionGen', 'SubstantiatedTransaction', 'ClaritySubstantiatedTransactionGen')


INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClaritySubstantiatedTransactionGen','AlegeusRecordId','RecordId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClaritySubstantiatedTransactionGen','AlegeusTPAId','TPAId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClaritySubstantiatedTransactionGen','TPATransactionId','SettlementSequenceNumber');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClaritySubstantiatedTransactionGen','AlegeusTransactionStatus','TransactionStatus');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClaritySubstantiatedTransactionGen','SettlementDate','SettlementDate');
  


Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('Clarity_Substantiated_TransactionsGen', 'Clarity_Substantiated_TransactionsGen', 'GEN_ALG_SUBSTANT_TRANSACTION', 1, NULL, 'staging\Clarity\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Clarity_ALGSubstantiatedTxnImport_schema.xml', 'Clarity', NULL, 'ClaritySubstantiatedTransactionGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('Clarity_Substantiated_TransactionsGen', 'Clarity_Substantiated_TransactionsGen', 'PUSH', 2, 'staging\Clarity\out\transactions', 'ftp\Clarity\fromcxc\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Clarity_MAT_*.psv',NULL, 'Clarity', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('Clarity_Substantiated_TransactionsGen', 'Clarity_Substantiated_TransactionsGen', 'ARCHIVE', 3, 'staging\Clarity\out\transactions', 'archive\Clarity\out\transactions', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Clarity_MAT_*.psv',NULL, 'Clarity', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('Clarity_Substantiated_TransactionsGen','Clarity_Substantiated_TransactionsGen','Y','Y');



-----Generate Transaction Substantiation Audit Report----
insert [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
values (N'ClarityTransactions_Audit', N'ClarityTransactions_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)
 
insert [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
values (N'ClarityTransactions_Audit', N'ClarityTransactions_Audit', N'CXCTRANSACTIONAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'Clarity', null, null, null);

insert [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
values (N'ClarityTransactions_Audit', N'ClarityTransactions_Audit', N'Y', N'Y')

 

--MetaData for Metric update
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Clarity_MetricUpdate', N'Clarity_MetricUpdate', N'Clarity', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_MetricUpdate', N'Clarity_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'Clarity', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Clarity_MetricUpdate', N'Clarity_MetricUpdate', N'Y', N'Y');



--XOut Valid Consolidated Claims
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_ValidConsolidatedClaims_XOut', 'Clarity_ValidConsolidatedClaims_XOut', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_ValidConsolidatedClaims_XOut', 'Clarity_ValidConsolidatedClaims_XOut', 'XOUT_VALID_CONSOLIDATED_CLAIMS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Clarity', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Clarity_ValidConsolidatedClaims_XOut','Clarity_ValidConsolidatedClaims_XOut','Y','Y');



--XOut Valid Transactions
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_ValidTransactions_XOut', 'Clarity_ValidTransactions_XOut', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_ValidTransactions_XOut', 'Clarity_ValidTransactions_XOut', 'XOUT_VALID_TRANSACTIONS', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Clarity', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Clarity_ValidTransactions_XOut','Clarity_ValidTransactions_XOut','Y','Y');



----- Generate Employee Claim Balance Amount file 
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('ClarityEmployeeClaimBalanceAmtGen', 'ConsolidatedClaim', 'ClarityEmployeeClaimBalanceAmtGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClarityEmployeeClaimBalanceAmtGen','EIN','EIN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClarityEmployeeClaimBalanceAmtGen','GroupId','TPAEmployerId');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClarityEmployeeClaimBalanceAmtGen','ParticipantSSN','EmployeeSSN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClarityEmployeeClaimBalanceAmtGen','Channel','Channel');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClarityEmployeeClaimBalanceAmtGen','BenefitTermDate','PlanEndDate');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClarityEmployeeClaimBalanceAmtGen','BalanceAmt','BalanceAmount');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('ClarityEmployeeClaimBalanceAmtGen','NoteDetails','NoteDetails');	

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('Clarity_EmployeeClaimBalance_Gen', 'Clarity_EmployeeClaimBalance_Gen', 'GEN_EMPLOYEECLAIM_BALANCEAMT', 1, NULL, 'staging\Clarity\out\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Clarity_EmployeeClaimBalanceAmt_schema.xml', 'Clarity', NULL, 'ClarityEmployeeClaimBalanceAmtGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('Clarity_EmployeeClaimBalance_Gen', 'Clarity_EmployeeClaimBalance_Gen', 'PUSH', 2, 'staging\Clarity\out\manual', 'ftp\Clarity\fromcxc\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Clarity_EMPLOYEECLAIMBALAMT_*.psv',NULL, 'Clarity', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('Clarity_EmployeeClaimBalance_Gen', 'Clarity_EmployeeClaimBalance_Gen', 'ARCHIVE', 3, 'staging\Clarity\out\manual', 'archive\Clarity\out\manual', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Clarity_EMPLOYEECLAIMBALAMT_*.psv',NULL, 'Clarity', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('Clarity_EmployeeClaimBalance_Gen','Clarity_EmployeeClaimBalance_Gen','Y','Y');



-- Processed Flags
--Claim
insert into Flag values('NOPART', 'Filtered', 'Clarity', 'Participant SSN is missing in Claim', 'Claim');
insert into Flag values('ZEROAMT', 'Filtered', 'Clarity', 'Copay, Deductible and Coins are all zero', 'Claim');
insert into Flag values('DUP', 'Filtered', 'Clarity', 'Claim is a duplicate of another Claim', 'Claim');
insert into Flag values('ADJ', 'Filtered', 'Clarity', 'Claim is an Adjustment of another Claim', 'Claim');
insert into Flag values('NEG', 'Filtered', 'Clarity', 'Claim is a Reversal of another Claim', 'Claim');
insert into Flag values('TBD', 'Pending', 'Clarity', 'Claim is being processed', 'Claim');
INSERT INTO Flag VALUES('CONSOLIDATED', 'Complete', 'Clarity', 'Claim Lines have been consolidated', 'Claim');


--Consolidated Claim
INSERT INTO Flag VALUES('OLD', 'Filtered', 'Clarity', 'Claim is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('INVGRP', 'Manual', 'Clarity', 'Employer/Group is missing in Eligibility Filter', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Manual', 'Clarity', 'Employee does not have a plan for Substantiation', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('ONLYCOPAY', 'Filtered', 'Clarity', 'Claim has only Copay', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('TOBEMATCHED', 'Pending', 'Clarity', 'Claim yet to be successfully matched with Transaction(s)', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('MATCHED', 'Complete', 'Clarity', 'Claim successfully matched with one or more Transaction(s)', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XINVGRP', 'Filtered', 'Clarity', 'Claim with Employer/Group is missing in Eligibility Filter is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'Clarity', 'Claim where Employee does not have a plan for Substantiation is now past Plan End', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XMATCHED', 'Pending', 'Clarity', 'Claim partially matched with one or more Transaction(s) is now past Plan End', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XTOBEMATCHED', 'Pending', 'Clarity', 'Claim yet to be successfully matched with Transaction(s)  is now past Plan End', 'ConsolidatedClaim');

INSERT INTO Flag VALUES('XXMATCHED', 'Filtered', 'Clarity', 'Claim partially matched with one or more Transaction(s) is now not Eligible', 'ConsolidatedClaim');
INSERT INTO Flag VALUES('XXTOBEMATCHED', 'Filtered', 'Clarity', 'Claim yet to be successfully matched with Transaction(s) is now not Eligible', 'ConsolidatedClaim');


--Debit Card Transaction
INSERT INTO Flag VALUES('OLDTRAN', 'Filtered', 'Clarity', 'Transaction is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('DUP', 'Filtered', 'Clarity', 'Is a duplicate of another Transaction', 'Transaction');
INSERT INTO Flag VALUES('INVGRP','Filtered', 'Clarity', 'Employer/Group is missing in Eligibility Filter', 'Transaction')
INSERT INTO Flag VALUES('INELIGCHNL', 'Filtered', 'Clarity', 'Is not an eligible Channel', 'Transaction');
INSERT INTO Flag VALUES('INVCHNL', 'Filtered', 'Clarity', 'Is not a valid Channel', 'Transaction');
INSERT INTO Flag VALUES('NOSUBSTANT', 'Filtered', 'Clarity', 'Transaction date outside of plan year', 'Transaction');

INSERT INTO Flag VALUES('TOBESUBSTANTIATED', 'Pending', 'Clarity', 'Transaction not considered for Substantiation', 'Transaction');
INSERT INTO Flag VALUES('NOCLAIMS', 'Pending', 'Clarity', 'There are no unmatched claims for this ParticipantSSN', 'Transaction');
INSERT INTO Flag VALUES('NOMATCH', 'Pending', 'Clarity', 'Transaction could not be Substantiated', 'Transaction');

INSERT INTO Flag VALUES('TPASUBSTANT', 'Complete', 'Clarity', 'Transaction substantiated by TPA', 'Transaction');
INSERT INTO Flag VALUES('CXCSUBSTANT', 'Complete', 'Clarity', 'Transaction substantiated by CXC', 'Transaction');

INSERT INTO Flag VALUES('XINVGRP','Filtered', 'Clarity', 'Transaction with Employer/Group missing in Eligibility Filter is now past Plan End', 'Transaction')
INSERT INTO Flag VALUES('XNOSUBSTANT', 'Filtered', 'Clarity', 'Transaction where Employee does not have a plan is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XNOCLAIMS', 'Pending', 'Clarity', 'Transaction with no claims is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('XNOMATCH', 'Pending', 'Clarity', 'Transaction which could not be Substantiated is now past Plan End', 'Transaction');
INSERT INTO Flag VALUES('XCXCSUBSTANT', 'Complete', 'Clarity', 'Transaction substantiated by CXC is now past Plan End', 'Transaction');

INSERT INTO Flag VALUES('XXNOCLAIMS', 'Filtered', 'Clarity', 'Transaction with no claims is now not Eligible', 'Transaction');
INSERT INTO Flag VALUES('XXNOMATCH', 'Filtered', 'Clarity', 'Transaction which could not be Substantiated is now not Eligible', 'Transaction');


--Substantiation Transaction
INSERT INTO Flag VALUES('TBD', 'Pending', 'Clarity', 'Subtantiated Transaction not sent to TPA yet', 'SubstantiatedTrans');
INSERT INTO Flag VALUES('Y', 'Complete', 'Clarity', 'Subtantiated Transaction sent to TPA', 'SubstantiatedTrans');





