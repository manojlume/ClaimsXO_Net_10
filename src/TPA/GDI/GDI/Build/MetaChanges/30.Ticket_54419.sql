
delete from monitor -- to delete old TASC rows
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GDI_Aetna_rx_%.txt', 6, 'GDI', 'Aetna', 'P', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GRP%_CLM_%.csv', 6, 'GDI', 'Anthem', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GRP%_CLM_%.csv', 6, 'GDI', 'AnthemMCULIT', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GRP%_CLM_%.csv', 6, 'GDI', 'AnthemMEABT', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GDIClaims_%.txt', 6, 'GDI', 'CHO', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'CCI_GDI_CCOMM_HRATPA_EDL_%.txt', 6, 'GDI', 'CtCare', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'CTCARE_CONV_%.csv', 6, 'GDI', 'CtCare', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GDI_FallonHealth_IN_%.txt', 6, 'GDI', 'Fallon', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'MMS_Claims_%.csv', 6, 'GDI', 'MMS', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GDI_Aetna_med_%.txt', 4, 'GDI', 'Aetna', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'AHP_GDYN_Weekly_prvclm_%.csv', 4, 'GDI', 'Allways', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'AHP_GDYN_Weekly_BH_%.csv', 4, 'GDI', 'Allways', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'AHP_GDYN_Weekly_RX_%.csv', 4, 'GDI', 'Allways', 'P', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GDI_BSNENY_%_Med_Claim-%.csv', 6, 'GDI', 'BSNENY', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'GDI_BSNENY_%_Rx_Claim-%.csv', 6, 'GDI', 'BSNENY', 'P', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'HealthPlans%.txt', 4, 'GDI', 'HealthPlans', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'extr_gdyn_claim_%.txt', 4, 'GDI', 'HPHC', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'extr_gdyn_pharmacy_%.txt', 4, 'GDI', 'HPHC', 'P', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'MMS_Claims_%.csv', 4, 'GDI', 'MMS', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'hra_medical_claim_xtract_gdi_%.lst', 4, 'GDI', 'Tufts', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (0, 'hra_pharmacy_claim_xtract_GDI_%.lst', 4, 'GDI', 'Tufts', 'P', null)






INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'GDI_AlertGen', N'GDI_AlertGen', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'GDI_AlertGen', N'GDI_AlertGen', N'Y', N'Y')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'GDI_AlertGen', N'GDI_AlertGen', N'MISSING_CLAIM_FEED', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'GDI', null, null, null)

