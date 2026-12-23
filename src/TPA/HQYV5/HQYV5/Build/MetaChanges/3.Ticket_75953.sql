


--Metadata for HQYV5 Eligibility insert
delete from LifeCycle where CycleId = 'HQYV5_EligibilityFilterIns' and CycleState ='TRUNCATE'  and CycleStateSeq = 2
update LifeCycle set CycleStateSeq = CycleStateSeq -1  where CycleId = 'HQYV5_EligibilityFilterIns' and CycleStateSeq > 2




--HQYV5 Eligibility Filter Processing
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HQYV5_EligibilityFilterProc', N'HQYV5_EligibilityFilterProc', N'HQYV5', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'HQYV5_EligibilityFilterProc', N'HQYV5_EligibilityFilterProc', N'MAINTAIN_ELIGIBILITY', 1, null, null, CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'HQYV5', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HQYV5_EligibilityFilterProc', N'HQYV5_EligibilityFilterProc', N'Y', N'Y');





