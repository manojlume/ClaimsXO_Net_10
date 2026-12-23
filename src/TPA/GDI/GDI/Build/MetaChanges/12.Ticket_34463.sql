

--Community Health Options Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('CommunityHealthOptions','Claim','CommunityHealthOptions');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','AdjustmentType','Adjustment_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ClaimRecordNum','Service_Line_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','CoIns','Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','DependencyCode','Relationship_To_Subscriber_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','EIN','External_Account_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','EmployeeFirstName','Employee_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','EmployeeLastName','Employee_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','PatientFirstName','Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','PatientLastName','Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','PatientSSN','Member_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','PayorId','Employee_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProcedureCode','Procedure_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderAddress1','Provider_Address1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderAddress2','Provider_Address2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderCity','Provider_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderFirstName','Provider_First_Name_Or_Provider_Facility_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderId','Provider_Tax_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderLastName','Provider_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderState','Provider_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ProviderZip','Provider_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ServiceFrom','Service_Begin_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ServiceTo','Service_End_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CommunityHealthOptions','ServiceType','Channel');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('CommunityHealthOptions_ClaimIns', 'CommunityHealthOptions_ClaimIns', 'CHO', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('CommunityHealthOptions_ClaimIns','CommunityHealthOptions_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('CommunityHealthOptions_ClaimIns', 'CommunityHealthOptions_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\CHO', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDIClaims_*.txt', null, 'GDI', 'CHO', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('CommunityHealthOptions_ClaimIns', 'CommunityHealthOptions_ClaimIns', 'INSERT_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'CommunityHealthOptions_schema.xml', 'GDI', 'CHO', 'CommunityHealthOptions');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('CommunityHealthOptions_ClaimIns', 'CommunityHealthOptions_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GDIClaims_*.txt', null, 'GDI', 'CHO', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('CommunityHealthOptions_ClaimIns','CommunityHealthOptions_ClaimIns','Y','Y');











