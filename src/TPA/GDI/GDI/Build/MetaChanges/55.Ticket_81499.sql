
--Add meta for GDI Flores employer ParaPharm 


update LifeCycle set CycleStateSeq = CycleStateSeq + 1 where CycleId = 'GDI_ClaimGen' and CycleStateSeq >= 3

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 3, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Aetna', null, null, '236123', 'FLORES');



update LifeCycle set CycleStateSeq = CycleStateSeq + 1 where CycleId = 'GDI_RClaimGen' and CycleStateSeq >= 3

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 3, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'Aetna', null, null, '236123', 'FLORES');



update LifeCycle set CycleStateSeq = CycleStateSeq + 1 where CycleId = 'GDI_ClaimReGen' and CycleStateSeq >= 3

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 3, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Aetna', null, null, '236123', 'FLORES');

