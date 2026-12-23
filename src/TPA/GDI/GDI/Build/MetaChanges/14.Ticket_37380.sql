--AnthemMEWA Claim Insert


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIAnthemMCULIT_ClaimIns', 'GDIAnthemMCULIT_ClaimIns', 'AnthemMCULIT', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIAnthemMCULIT_ClaimIns','GDIAnthemMCULIT_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIAnthemMCULIT_ClaimIns', 'GDIAnthemMCULIT_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\AnthemMCULIT', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GRP*.csv', null, 'GDI', 'AnthemMCULIT', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIAnthemMCULIT_ClaimIns', 'GDIAnthemMCULIT_ClaimIns', 'INSERT_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AnthemMCULIT_schema.xml', 'GDI', 'AnthemMCULIT', 'AnthemClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIAnthemMCULIT_ClaimIns', 'GDIAnthemMCULIT_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GRP*.csv', null, 'GDI', 'AnthemMCULIT', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIAnthemMCULIT_ClaimIns','GDIAnthemMCULIT_ClaimIns','Y','Y');



