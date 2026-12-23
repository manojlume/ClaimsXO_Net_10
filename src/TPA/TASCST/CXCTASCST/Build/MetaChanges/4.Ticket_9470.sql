 -- EyeMed ClaimIns Lifecycle
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('TASCSTEyeMed_ClaimIns', 'TASCSTEyeMed_ClaimIns', 'EyeMed', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTEyeMed_ClaimIns', 'TASCSTEyeMed_ClaimIns', 'PULL', 1, 'ftp\TASC\STXO\tocxc\claims\EyeMed', 'staging\TASCST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_EyeMed_*.csv', null, 'TASCST', 'EyeMed', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTEyeMed_ClaimIns', 'TASCSTEyeMed_ClaimIns', 'INSERT_CLAIM', 2, 'staging\TASCST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TASCST_Carrier_ClaimRecord_schema.xml', 'TASCST', 'EyeMed', 'TASCSTCarrierClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('TASCSTEyeMed_ClaimIns', 'TASCSTEyeMed_ClaimIns', 'ARCHIVE', 3, 'staging\TASCST\in\claims', 'archive\TASCST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'TASCST_EyeMed_*.csv', null, 'TASCST', 'EyeMed', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('TASCSTEyeMed_ClaimIns','TASCSTEyeMed_ClaimIns','Y','Y');


--TASCST Check Duplicate Claims

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('TASCST_CheckDuplicateClaim', 'TASCST_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 3, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'TASCST', 'EyeMed', null, null);
