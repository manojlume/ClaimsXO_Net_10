
--Clarity GroupMap insert 
insert into CXCMapMaster (MapId, TableName, MapType) Values('ClarityGroupMap','Groupmap','ClarityGroupMap');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityGroupMap','CarrierId','CarrierId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityGroupMap','EIN','EIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityGroupMap','GroupId','GroupId');
 

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Clarity_GroupMapIns', N'Clarity_GroupMapIns', N'Clarity', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Clarity_GroupMapIns', N'Clarity_GroupMapIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_GroupMapIns', N'Clarity_GroupMapIns', N'PULL', 1, N'ftp\Clarity\tocxc\map', N'staging\Clarity\in\map', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Clarity_GroupMapping_*.csv', null, 'Clarity', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_GroupMapIns', N'Clarity_GroupMapIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'GROUP_MAP', null, 'Clarity', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_GroupMapIns', N'Clarity_GroupMapIns', N'INSERT_GROUP_MAP', 3, N'staging\Clarity\in\map', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'Clarity_GroupMap_schema.xml', 'Clarity', null, 'ClarityGroupMap');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Clarity_GroupMapIns', N'Clarity_GroupMapIns', N'ARCHIVE', 4, N'staging\Clarity\in\map', N'archive\Clarity\in\map', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Clarity_GroupMapping_*.csv', null, 'Clarity', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Clarity_GroupMapIns', N'Clarity_GroupMapIns', N'Y', N'Y');




-- TrustMark claim

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ClarityTrustMark_ClaimIns', 'ClarityTrustMark_ClaimIns', 'TrustMark', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ClarityTrustMark_ClaimIns','ClarityTrustMark_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ClarityTrustMark_ClaimIns', 'ClarityTrustMark_ClaimIns', 'PULL', 1, 'ftp\Clarity\tocxc\claims\TrustMark', 'staging\Clarity\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Clarity_TrustMark_N70600_*.csv', null, 'Clarity', 'TrustMark', null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('ClarityTrustMark_ClaimIns', 'ClarityTrustMark_ClaimIns', 'INSERT_CLAIM', 2, 'staging\Clarity\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Clarity_TrustMarkClaim_schema.xml', 'Clarity', 'TrustMark', 'ClarityTrustMarkClaim', 'H'); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ClarityTrustMark_ClaimIns', 'ClarityTrustMark_ClaimIns', 'ARCHIVE', 3, 'staging\Clarity\in\claims', 'archive\Clarity\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Clarity_TrustMark_N70600_*.csv', null, 'Clarity', 'TrustMark', null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('ClarityTrustMark_ClaimIns','ClarityTrustMark_ClaimIns','Y','Y'); 


insert into CXCMapMaster (MapId, TableName, MapType) Values('ClarityTrustMarkClaim','Claim','ClarityTrustMarkClaim');
 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','AmtAllowed','AllowedAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','AmtCharged','ClaimedAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','AmtPaid','PaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','CoIns' ,'CoInsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','Deductible','DeductibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','EIN' ,'GroupNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','EmployeeFirstName','FirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','EmployeeLastName','LastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','PatientFirstName','PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','PatientId','PatientNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','PatientDOB','BirthDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','PatientLastName','PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','PayorId','SocialSecurityNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ProviderAddress1','AddressLine11');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ProviderAddress2','AddressLine21');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ProviderCity','CityCode1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ProviderId','ProviderNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ProviderName','ProviderFullName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ProviderState','StateCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ProviderZip','ZIPCode1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ReimbursementDate','PaidDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ServiceFrom','DateofServiceBegin');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ServiceTo','DateofServiceEnd');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','ServiceTypeCode','ServiceCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','SubscriberId','MemberNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','UserDefined1','BenefitPackage');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','UserDefined2','FormCode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityTrustMarkClaim','UserDefined3','ModifierCode');



-- Move Claim Error Files from log to staging

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_ErrorFilesMove', 'Clarity_ErrorFilesMove', 'MOVE_ERROR_FILES_FOR_STAGING', 1, null, 'staging\Clarity\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, '*.csv', null, 'Clarity', null, null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Clarity_ErrorFilesMove', 'Clarity_ErrorFilesMove', 'Push_Claim', 2, 'staging\Clarity\out\manual', 'ftp\Clarity\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*.csv', null,'Clarity', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('Clarity_ErrorFilesMove', 'Clarity_ErrorFilesMove', 'CLAIMARCH', 3, 'staging\Clarity\out\manual', 'archive\Clarity\out\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'*.csv', null, 'Clarity', null, null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('Clarity_ErrorFilesMove','Clarity_ErrorFilesMove','Y','Y'); 

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_ErrorFilesMove', 'Clarity_ErrorFilesMove', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Clarity_ErrorFilesMove','Clarity_ErrorFilesMove',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 
