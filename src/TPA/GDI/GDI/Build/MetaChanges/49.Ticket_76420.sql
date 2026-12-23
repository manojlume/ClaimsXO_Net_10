update lifecycle set CycleStateSeq = CycleStateSeq + 1 where CycleId = 'GDI_ClaimGen' and cyclestateseq > '7'

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 8, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C50529');


update lifecycle set CycleStateSeq = CycleStateSeq + 1 where CycleId = 'GDI_ClaimReGen' and cyclestateseq > '7'

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 8, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C50529');


update lifecycle set CycleStateSeq = CycleStateSeq + 1 where CycleId = 'GDI_RClaimGen' and cyclestateseq > '7'

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 8, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'HPHC', null, null, 'C50529');

