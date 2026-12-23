--Consolidated Claim
INSERT INTO Flag VALUES('LOCKED', 'Filtered', 'HQY', 'Claim Finalized by TPA', 'ConsolidatedClaim');



-- Lock & Reverse TPA Finalized Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQY_TPAFinalizedClaimRev', 'HQY_TPAFinalizedClaimRev', 'PROCESS_TPA_FINALIZED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQY_TPAFinalizedClaimRev', 'HQY_TPAFinalizedClaimRev', 'HQY', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQY_TPAFinalizedClaimRev', 'HQY_TPAFinalizedClaimRev', 'Y', 'Y')


