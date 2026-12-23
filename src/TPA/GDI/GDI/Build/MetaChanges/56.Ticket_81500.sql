-- Added mapping for TargetSystem for GDI Client insert

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('GDICLIENT','TargetSystem','TargetSystem');

--Delete Lifecycles for GDI Claim Gen, Reprocess and ReGen

Delete from LifeCycle where TPAId='GDI' and CycleId = 'GDI_ClaimGen' and Program = 'FLORES'

Delete from LifeCycle where TPAId='GDI' and CycleId = 'GDI_RClaimGen' and Program = 'FLORES'

Delete from LifeCycle where TPAId='GDI' and CycleId = 'GDI_ClaimReGen' and Program = 'FLORES'

-------------------------------------

-- GDI Claim Gen

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [MapType],[ServiceType], [Program]) 
VALUES ('GDI_ClaimGen', 'GDI_ClaimGen', 'GEN_LH1_CLAIM', 1, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI',  null, null, 'FLORES');

update LifeCycle set CycleStateSeq=2 where TPAId='GDI' and CycleId='GDI_ClaimGen' and CycleStateSeq=6
update LifeCycle set CycleStateSeq=3 where TPAId='GDI' and CycleId='GDI_ClaimGen' and CycleStateSeq=7
update LifeCycle set CycleStateSeq=4 where TPAId='GDI' and CycleId='GDI_ClaimGen' and CycleStateSeq=8
update LifeCycle set CycleStateSeq=5 where TPAId='GDI' and CycleId='GDI_ClaimGen' and CycleStateSeq=11
update LifeCycle set CycleStateSeq=6 where TPAId='GDI' and CycleId='GDI_ClaimGen' and CycleStateSeq=12
update LifeCycle set CycleStateSeq=7 where TPAId='GDI' and CycleId='GDI_ClaimGen' and CycleStateSeq=13

-- GDI Claims Reprocess

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [MapType],[ServiceType], [Program]) 
VALUES ('GDI_RClaimGen', 'GDI_RClaimGen', 'GEN_LH1_CLAIM_REPROCESS', 1, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI',  null, null, 'FLORES');

update LifeCycle set CycleStateSeq=2 where TPAId='GDI' and CycleId='GDI_RClaimGen' and CycleStateSeq=6
update LifeCycle set CycleStateSeq=3 where TPAId='GDI' and CycleId='GDI_RClaimGen' and CycleStateSeq=7
update LifeCycle set CycleStateSeq=4 where TPAId='GDI' and CycleId='GDI_RClaimGen' and CycleStateSeq=8
update LifeCycle set CycleStateSeq=5 where TPAId='GDI' and CycleId='GDI_RClaimGen' and CycleStateSeq=11
update LifeCycle set CycleStateSeq=6 where TPAId='GDI' and CycleId='GDI_RClaimGen' and CycleStateSeq=12
update LifeCycle set CycleStateSeq=7 where TPAId='GDI' and CycleId='GDI_RClaimGen' and CycleStateSeq=13


--GDI Claims ReGen

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId],[MapType],[ServiceType], [Program]) 
VALUES ('GDI_ClaimReGen', 'GDI_ClaimReGen', 'GEN_LH1_CLAIM_REGEN', 1, null, 'staging\GDI\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, null, 'GDI', null, null, 'FLORES');


update LifeCycle set CycleStateSeq=2 where TPAId='GDI' and CycleId='GDI_ClaimReGen' and CycleStateSeq=6
update LifeCycle set CycleStateSeq=3 where TPAId='GDI' and CycleId='GDI_ClaimReGen' and CycleStateSeq=7
update LifeCycle set CycleStateSeq=4 where TPAId='GDI' and CycleId='GDI_ClaimReGen' and CycleStateSeq=8
update LifeCycle set CycleStateSeq=5 where TPAId='GDI' and CycleId='GDI_ClaimReGen' and CycleStateSeq=11
update LifeCycle set CycleStateSeq=6 where TPAId='GDI' and CycleId='GDI_ClaimReGen' and CycleStateSeq=12
update LifeCycle set CycleStateSeq=7 where TPAId='GDI' and CycleId='GDI_ClaimReGen' and CycleStateSeq=13