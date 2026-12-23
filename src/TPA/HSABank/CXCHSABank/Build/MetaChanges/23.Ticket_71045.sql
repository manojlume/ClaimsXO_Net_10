

-- Alert for missing feeds
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_CareFirst_589312_HSAB_Claims_%.txt', null, 'HSAB', 'CareFirst', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_DDVA_209261_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalVA', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_UHC_102266_HSAB_Claims_%.txt', null, 'HSAB', 'UHC', 'H', null)



INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'HSAB_AlertGen', N'HSAB_AlertGen', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'HSAB_AlertGen', N'HSAB_AlertGen', N'Y', N'Y')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'HSAB_AlertGen', N'HSAB_AlertGen', N'MISSING_CLAIM_FEED', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'HSAB', null, null, null)


