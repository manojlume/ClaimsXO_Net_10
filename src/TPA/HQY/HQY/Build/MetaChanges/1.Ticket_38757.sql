

--Finalized Claims Insert
insert into CXCMapMaster (MapId, TableName, MapType) Values('HQYTPAFinalizedClaim','FinalizedClaim','HQYTPAFinalizedClaim'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYTPAFinalizedClaim','ClaimNumber','ClaimNumber');
 
 
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HQY_TPA_Finalized_ClaimIns', 'HQY_TPA_Finalized_ClaimIns', 'HQY', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);
 
INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_TPA_Finalized_ClaimIns', 'HQY_TPA_Finalized_ClaimIns', 'PULL', 1, 'ftp\HQY\tocxc\finalizedClaims', 'staging\HQY\in\finalizedClaims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQY_Filter_Claim_*.txt', null, 'HQY', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_TPA_Finalized_ClaimIns', 'HQY_TPA_Finalized_ClaimIns', 'INSERT_FINALIZED_CLAIM', 2, 'staging\HQY\in\finalizedClaims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HQY_TPA_Finalized_Claims_schema.xml', 'HQY', null, 'HQYTPAFinalizedClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HQY_TPA_Finalized_ClaimIns', 'HQY_TPA_Finalized_ClaimIns', 'ARCHIVE', 3, 'staging\HQY\in\finalizedClaims', 'archive\HQY\in\finalizedClaims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HQY_Filter_Claim_*.txt', null, 'HQY', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HQY_TPA_Finalized_ClaimIns','HQY_TPA_Finalized_ClaimIns','Y','Y');