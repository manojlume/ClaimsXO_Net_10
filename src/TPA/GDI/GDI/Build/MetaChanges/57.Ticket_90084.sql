
--meta for UHC post validate claim state

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('GDI_ClaimProc', 'GDI_ClaimProc', 'UPDATE_POSTVALIDATE', 5, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', 'UHC', null, 'H');

update Lifecycle set CycleStateSeq = 6
where CycleId = 'GDI_ClaimProc'
and CycleState = 'UPDATE_CLAIM_FOR_PROVIDER_DISCOUNT'
and CycleStateSeq = 5