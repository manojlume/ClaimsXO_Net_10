-- Validate TPA Finalized Transactions
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQY_TPAFinalizedTxnProc', 'HQY_TPAFinalizedTxnProc', 'VALIDATE_TPA_FINALIZED_TXN', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQY_TPAFinalizedTxnProc', 'HQY_TPAFinalizedTxnProc', 'HQY', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQY_TPAFinalizedTxnProc', 'HQY_TPAFinalizedTxnProc', 'Y', 'Y')


--Finalized Transaction
--INSERT INTO Flag VALUES('TBD', 'Pending', 'HQY', 'Finalized Transaction has not yet been processed', 'FinalizedTrans');
INSERT INTO Flag VALUES('DUPLICATE', 'Filtered', 'HQY', 'Finalized Transaction is a duplicate', 'FinalizedTrans');
INSERT INTO Flag VALUES('MISSING', 'Pending', 'HQY', 'Finalized Transaction is missing', 'FinalizedTrans');
INSERT INTO Flag VALUES('INELIGIBLE', 'Filtered', 'HQY', 'Finalized Transaction is not an eligible Transaction', 'FinalizedTrans');  
INSERT INTO Flag VALUES('FLAGGED', 'Filtered', 'HQY', 'Finalized Transaction is flagged Transaction', 'FinalizedTrans');
--INSERT INTO Flag VALUES('ALREADYLOCKED','Filtered', 'HQY', 'Finalized Transaction is Locked', 'FinalizedTrans')
INSERT INTO Flag VALUES('Y','Complete', 'HQY', 'Finalized Transaction is Locked', 'FinalizedTrans')
