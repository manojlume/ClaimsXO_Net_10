

--Allways BehavioralHealth Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('AllwaysBehavioralHealth','Claim','AllwaysBehavioralHealth');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','CoIns','Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','DependencyCode','Relationship_To_Subscriber_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','DivisionId','Division_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','EIN','External_Account_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','InNetwork','Network_Provider_Indicator');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','PatientFirstName','Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','PatientId','NHP_Member_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','PatientLastName','Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','PatientSSN','Member_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','PayorId','Subscriber_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderAddress1','Provider_Address1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderAddress2','Provider_Address2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderCity','Provider_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderFirstName','Provider_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderId','Provider_Tax_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderLastName','Provider_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderName','Behavioral_Facility_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderNum','Group_Practice_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderState','Provider_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ProviderZip','Provider_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ReimbursementDate','Paid_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ServiceFrom','Service_Begin_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','ServiceTo','Service_End_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','SubscriberId','NHP_Subscriber_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','UserDefined1','Carrier_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysBehavioralHealth','UserDefined2','NHP_Account_ID');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('AllwaysBehavioralHealth_ClaimIns', 'AllwaysBehavioralHealth_ClaimIns', 'Allways', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('AllwaysBehavioralHealth_ClaimIns','AllwaysBehavioralHealth_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('AllwaysBehavioralHealth_ClaimIns', 'AllwaysBehavioralHealth_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\Allways', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRConcepts_Weekly_BH_*.csv', null, 'GDI', 'Allways', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('AllwaysBehavioralHealth_ClaimIns', 'AllwaysBehavioralHealth_ClaimIns', 'INSERT_BEHAVIORAL_HEALTH_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AllwaysBehavioralHealth_schema.xml', 'GDI', 'Allways', 'AllwaysBehavioralHealth', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('AllwaysBehavioralHealth_ClaimIns', 'AllwaysBehavioralHealth_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRConcepts_Weekly_BH_*.csv', null, 'GDI', 'Allways', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('AllwaysBehavioralHealth_ClaimIns','AllwaysBehavioralHealth_ClaimIns','Y','Y');













--Allways Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('AllwaysMedical','Claim','AllwaysMedical');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','CoIns','Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','DependencyCode','Relationship_To_Subscriber_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','DivisionId','Division_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','EIN','External_Account_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','InNetwork','Network_Provider_Indicator');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','PatientFirstName','Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','PatientId','NHP_Member_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','PatientLastName','Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','PatientSSN','Member_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','PayorId','Subscriber_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderAddress1','Provider_Address1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderAddress2','Provider_Address2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderCity','Provider_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderFirstName','Provider_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderId','Provider_Tax_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderLastName','Provider_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderName','Behavioral_Facility_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderNum','Group_Practice_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderState','Provider_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ProviderZip','Provider_Zip');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ReimbursementDate','Paid_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ServiceFrom','Service_Begin_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','ServiceTo','Service_End_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','SubscriberId','NHP_Subscriber_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','UserDefined1','Carrier_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysMedical','UserDefined2','NHP_Account_ID');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('AllwaysMedical_ClaimIns', 'AllwaysMedical_ClaimIns', 'Allways', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('AllwaysMedical_ClaimIns','AllwaysMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('AllwaysMedical_ClaimIns', 'AllwaysMedical_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\Allways', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA_Weekly_prvdm_*.csv', null, 'GDI', 'Allways', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('AllwaysMedical_ClaimIns', 'AllwaysMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AllwaysMedical_schema.xml', 'GDI', 'Allways', 'AllwaysMedical', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('AllwaysMedical_ClaimIns', 'AllwaysMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA_Weekly_prvdm_*.csv', null, 'GDI', 'Allways', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('AllwaysMedical_ClaimIns','AllwaysMedical_ClaimIns','Y','Y');













--Allways Pharma Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('AllwaysPharma','Claim','AllwaysPharma');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','AdjustmentType','Adjustment_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','CoIns','Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','DependencyCode','Relationship_to_Subscriber_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','DivisionId','Division_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','EIN','External_Account_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','EmployeeFirstName','Subscriber_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','EmployeeLastName','Subscriber_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','PatientFirstName','Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','PatientId','NHP_Member_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','PatientLastName','Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','PatientSSN','Member_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','PayorId','Subscriber_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','ProviderId','Pharmacy_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','ProviderName','Pharmacy_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','ReimbursementDate','Payment_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','ServiceFrom','Fill_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','SubscriberId','NHP_Subscriber_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','UserDefined1','Carrier_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','UserDefined2','NHP_Account_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('AllwaysPharma','UserDefined3','Reversal_Claim');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('AllwaysPharma_ClaimIns', 'AllwaysPharma_ClaimIns', 'Allways', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('AllwaysPharma_ClaimIns','AllwaysPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('AllwaysPharma_ClaimIns', 'AllwaysPharma_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\Allways', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRConcepts_Weekly_RX_*.csv', null, 'GDI', 'Allways', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('AllwaysPharma_ClaimIns', 'AllwaysPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AllwaysPharma_schema.xml', 'GDI', 'Allways', 'AllwaysPharma', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('AllwaysPharma_ClaimIns', 'AllwaysPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRConcepts_Weekly_RX_*.csv', null, 'GDI', 'Allways', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('AllwaysPharma_ClaimIns','AllwaysPharma_ClaimIns','Y','Y');



