 --Debit Card Transaction
 INSERT INTO Flag VALUES('LOCKED', 'Filtered', 'HQY', 'Transaction Substantiated by TPA', 'Transaction');

 
 
-- Lock & Reverse TPA Finalized Transactions
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQY_TPAFinalizedTxnRev', 'HQY_TPAFinalizedTxnRev', 'PROCESS_TPA_FINALIZED_TXN', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQY_TPAFinalizedTxnRev', 'HQY_TPAFinalizedTxnRev', 'HQY', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQY_TPAFinalizedTxnRev', 'HQY_TPAFinalizedTxnRev', 'Y', 'Y')