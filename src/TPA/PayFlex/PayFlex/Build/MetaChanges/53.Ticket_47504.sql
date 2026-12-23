INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlex_ErrorFilesMove', 'PayFlex_ErrorFilesMove', 'PayFlex', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlex_ErrorFilesMove','PayFlex_ErrorFilesMove',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlex_ErrorFilesMove', 'PayFlex_ErrorFilesMove', 'MOVE_ERROR_FILES_FOR_STAGING', 1, null, 'staging\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PayFlex_*.psv', null, 'PayFlex', null, null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('PayFlex_ErrorFilesMove', 'PayFlex_ErrorFilesMove', 'Push_Claim', 2, 'staging\PayFlex\out\manual', 'ftp\PayFlex\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PayFlex_*.psv', null,'PayFlex', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('PayFlex_ErrorFilesMove', 'PayFlex_ErrorFilesMove', 'CLAIMARCH', 3, 'staging\PayFlex\out\manual', 'archive\PayFlex\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'PayFlex_*.psv', null, 'PayFlex', null, null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('PayFlex_ErrorFilesMove','PayFlex_ErrorFilesMove','Y','Y'); 
