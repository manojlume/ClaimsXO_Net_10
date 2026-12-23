-- Validate TPA Finalized Consolidated Claims
INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern], [ConfigFile], [TPAId], [CarrierId], [MapType], [ServiceType], [EIN]) 
VALUES ('HQY_TPAFinalizedClaimProc', 'HQY_TPAFinalizedClaimProc', 'VALIDATE_TPA_FINALIZED_CLAIM', 1, NULL, NULL, CAST(N'00:00:00' AS Time), CAST(N'00:15:00' AS Time), NULL, NULL, NULL, 'HQY', NULL, NULL, NULL, NULL)

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES ('HQY_TPAFinalizedClaimProc', 'HQY_TPAFinalizedClaimProc', 'HQY', 'Y', CAST('2009-12-31 00:00:00.000' AS DateTime), NULL)

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES ('HQY_TPAFinalizedClaimProc', 'HQY_TPAFinalizedClaimProc', 'Y', 'Y')



--Finalized Consolidated Claim
--INSERT INTO Flag VALUES('TBD', 'Pending', 'HQY', 'Finalized Claim has not yet been processed', 'FinalizedClaim');
INSERT INTO Flag VALUES('DUPLICATE', 'Filtered', 'HQY', 'Finalized Claim is a duplicate', 'FinalizedClaim');
INSERT INTO Flag VALUES('MISSING', 'Pending', 'HQY', 'Finalized Claim is missing', 'FinalizedClaim');
INSERT INTO Flag VALUES('INELIGIBLE', 'Filtered', 'HQY', 'Finalized Claim is not an eligible Claim', 'FinalizedClaim');  
INSERT INTO Flag VALUES('FLAGGED', 'Filtered', 'HQY', 'Finalized Claim is flagged Claim', 'FinalizedClaim');
INSERT INTO Flag VALUES('MULTIPLE','Manual', 'HQY', 'Finalized Claim has multiple consolidations', 'FinalizedClaim')
--INSERT INTO Flag VALUES('ALREADYLOCKED','Filtered', 'HQY', 'Finalized Claim is Locked', 'FinalizedClaim')
INSERT INTO Flag VALUES('Y','Complete', 'HQY', 'Finalized Claim is Locked', 'FinalizedClaim')


