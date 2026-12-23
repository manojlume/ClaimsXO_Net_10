 -- METLIFE ClaimIns Lifecycle
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCSTMetlife_ClaimIns', 'TASCSTMetlife_ClaimIns', 'Metlife', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTMetlife_ClaimIns', 'TASCSTMetlife_ClaimIns', 'PULL', 1, 'ftp\TASC\STXO\tocxc\claims\Metlife', 'staging\TASCST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_Metlife_*.csv', null, 'TASCST', 'Metlife', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTMetlife_ClaimIns', 'TASCSTMetlife_ClaimIns', 'INSERT_CLAIM', 2, 'staging\TASCST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TASCST_Carrier_ClaimRecord_schema.xml', 'TASCST', 'Metlife', 'TASCSTCarrierClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTMetlife_ClaimIns', 'TASCSTMetlife_ClaimIns', 'ARCHIVE', 3, 'staging\TASCST\in\claims', 'archive\TASCST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_Metlife_*.csv', null, 'TASCST', 'Metlife', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCSTMetlife_ClaimIns','TASCSTMetlife_ClaimIns','Y','Y');
