--ABG HPHC Medical Claim Insert

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'HPHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'PULL', 1, 'ftp\ABG\toCXC\claims\HPHC', 'staging\ABG\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'extr_abghra_claim_*.txt', null, 'ABG', 'HPHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\ABG\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HPMedical_schema.xml', 'ABG', 'HPHC', 'HPMedicalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPMed_ClaimIns', 'ABGHPMed_ClaimIns', 'CLAIMARCH', 3, 'staging\ABG\in\claims', 'archive\ABG\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'extr_abghra_claim_*.txt', null, 'ABG', 'HPHC', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABGHPMed_ClaimIns','ABGHPMed_ClaimIns','Y','Y');



--ABG HPHC Pharma Claim Insert
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'HPHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'PULL', 1, 'ftp\ABG\toCXC\claims\HPHC', 'staging\ABG\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'extr_abghra_pharmacy_*.txt', null, 'ABG', 'HPHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\ABG\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'HPPharma_schema.xml',  'ABG', 'HPHC', 'HPPharmaClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ABGHPPharma_ClaimIns', 'ABGHPPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\ABG\in\claims', 'archive\ABG\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'extr_abghra_pharmacy_*.txt', null, 'ABG', 'HPHC', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ABGHPPharma_ClaimIns','ABGHPPharma_ClaimIns','Y','Y');

