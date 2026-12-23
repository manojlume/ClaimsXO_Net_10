--- Generate HSAB Trigger file 
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) 
values ('HSABTriggerFileGen', 'Eligibility', 'HSABTriggerFileGen')

INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','SubscriberSSN','FSAXSSN');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','Account','FSAXGroupNumber');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','SubscriberLastName','FSAXLastName');
INSERT [dbo].[CXCMap]  (MapId, TableColumnName, ColumnName) Values('HSABTriggerFileGen','SubscriberFirstName','FSAXFirstName');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HSAB_TriggeFile_Gen', 'HSAB_TriggeFile_Gen', 'GEN_TRIGGER_FILE', 1, NULL, 'staging\HSAB\out\xofilter', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'TriggerFile_Schema.xml', 'HSAB', NULL, 'HSABTriggerFileGen');

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HSAB_TriggeFile_Gen', 'HSAB_TriggeFile_Gen', 'PUSH', 2, 'staging\HSAB\out\xofilter', 'ftp\HSAB\fromcxc\xofilter', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HCSC-BCBSIL-FSA-Eligibility-File_*.txt',NULL, 'HSAB', NULL, NULL);

Insert LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
values ('HSAB_TriggeFile_Gen', 'HSAB_TriggeFile_Gen', 'ARCHIVE', 3, 'staging\HSAB\out\xofilter', 'archive\HSAB\out\xofilter', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'HCSC-BCBSIL-FSA-Eligibility-File_*.txt',NULL, 'HSAB', NULL, NULL);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
values ('HSAB_TriggeFile_Gen','HSAB_TriggeFile_Gen','Y','Y');