
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDI_ClaimPostAgg', 'GDI_ClaimPostAgg', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDI_ClaimPostAgg','GDI_ClaimPostAgg',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDI_ClaimPostAgg', 'GDI_ClaimPostAgg', 'APPLY_PROVIDER_DISCOUNT', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'GDI', null, null);
 
Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDI_ClaimPostAgg','GDI_ClaimPostAgg','Y','Y');



--Meta data for DiscountedCopay  table.
INSERT [dbo].[DiscountedCopay] ([TPAId], [CarrierId], [EIN], [Channel], [Providers], [Copay], [DiscountedCopay], [FlagNonDiscountedProviders], [FlagNonDiscountedCopay]) VALUES (N'GDI', N'Anthem', N'357813', N'H', N'300709677', 60.0000, 40.0000, 1, 1)
INSERT [dbo].[DiscountedCopay] ([TPAId], [CarrierId], [EIN], [Channel], [Providers], [Copay], [DiscountedCopay], [FlagNonDiscountedProviders], [FlagNonDiscountedCopay]) VALUES (N'GDI', N'Anthem', N'357813', N'H', N'020280367,020401481,203991455,020519727,020522860,043400668,020522938,201184704,201184756,020522032,222519596,020383487,020222150,208146980,043578297,454732236,020501547,770618679,465568612,474590481,621823382,463464240,463885261,262382365,461084049,020276210,900975592', 125.0000, 100.0000, 1, 1)
