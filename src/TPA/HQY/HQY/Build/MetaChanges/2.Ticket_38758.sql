
--Finalized Transactions Insert



insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYTPAFinalizedTransaction','FinalizedTransaction','HQYTPAFinalizedTransaction'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYTPAFinalizedTransaction','TPATransactionId','TransactionId');
 
 
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_TPAFinalized_TransactionIns', 'HQY_TPAFinalized_TransactionIns', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_TPAFinalized_TransactionIns', 'HQY_TPAFinalized_TransactionIns', 'PULL', 1, 'ftp\HQY\tocxc\finalizedTransactions', 'staging\HQY\in\finalizedTransactions', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQY_Filter_Transaction_*.txt', null, 'HQY', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_TPAFinalized_TransactionIns', 'HQY_TPAFinalized_TransactionIns', 'INSERT_FINALIZED_TRANSACTION', 2, 'staging\HQY\in\finalizedTransactions', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQY_TPA_Substantiated_Transactions_schema.xml', 'HQY', null, 'HQYTPAFinalizedTransaction');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_TPAFinalized_TransactionIns', 'HQY_TPAFinalized_TransactionIns', 'ARCHIVE', 3, 'staging\HQY\in\finalizedTransactions', 'archive\HQY\in\finalizedTransactions', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQY_Filter_Transaction_*.txt', null, 'HQY', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_TPAFinalized_TransactionIns','HQY_TPAFinalized_TransactionIns','Y','Y');
