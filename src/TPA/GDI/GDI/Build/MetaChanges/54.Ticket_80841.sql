

--Delete Lifecycles for GDI Claim Gen, Reprocess and ReGen

Delete from LifeCycle
where CycleId = 'GDI_ClaimGen'

Delete from LifeCycle
where CycleId = 'GDI_RClaimGen'

Delete from LifeCycle
where CycleId = 'GDI_ClaimReGen'

-------------------------------------

-- GDI Claim Gen



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 1, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Aetna', null, null, '188536', 'FLORES');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 2, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Aetna', null, null, '143274', 'FLORES');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 3, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Anthem', null, null, 'D15400', 'FLORES');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 4, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'CHO', null, null, 'G033900001', 'FLORES');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 5, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'MMS', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 6, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HNE', null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 7, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C50529');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 8, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C21809', 'FLORES');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 9, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C72865', 'FLORES');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 10, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'Push_Claim', 11, 'staging\GDI\out\claims', 'ftp\GDI\fromcxc\LH1', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'GDI_LH1_*.xml', null,'GDI', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'CLAIMARCH', 12, 'staging\GDI\out\claims', 'archive\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'GDI_LH1_*.xml', null, 'GDI', null, null, null);


-- GDI Claims Reprocess


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 1, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'Aetna', null, null, '188536', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 2, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'Aetna', null, null, '143274', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 3, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'Anthem', null, null, 'D15400', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 4, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'CHO', null, null, 'G033900001', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 5, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'MMS', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 6, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'HNE', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 7, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'HPHC', null, null, 'C50529');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 8, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'HPHC', null, null, 'C21809', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 9, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'HPHC', null, null, 'C72865', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 10, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', null, null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'Push_Claim', 11, 'staging\GDI\out\claims', 'ftp\GDI\fromcxc\LH1', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'GDI_REPROCESS_LH1_*.xml', null,'GDI', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'CLAIMARCH', 12, 'staging\GDI\out\claims', 'archive\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'GDI_REPROCESS_LH1_*.xml', null, 'GDI', null, null, null);

--GDI Claims ReGen


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 1, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Aetna', null, null, '188536', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 2, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Aetna', null, null, '143274', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 3, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'Anthem', null, null, 'D15400', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 4, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'CHO', null, null, 'G033900001', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType], [EIN]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 5, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'MMS', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 6, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HNE', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 7, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C50529');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 8, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C21809', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType],[EIN], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 9, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', 'HPHC', null, null, 'C72865', 'FLORES');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 10, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'Push_Claim', 11, 'staging\GDI\out\claims', 'ftp\GDI\fromcxc\LH1', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'GDI_REGEN_LH1_*.xml', null,'GDI', null, null, null);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'CLAIMARCH', 12, 'staging\GDI\out\claims', 'archive\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'GDI_REGEN_LH1_*.xml', null, 'GDI', null, null, null);
