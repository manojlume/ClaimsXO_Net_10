
--UHC Pharma Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('UHCPharmaClaim','Claim','UHCPharmaClaim');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','AdjustmentType','Processor_Payment_Clarification_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ClaimNumber','Cross_Reference_Transaction_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ClaimRecordNum','Claim_Sequence_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','CoIns','CoInsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','DependencyCode','Member_TIC_Relationship');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','EIN','Member_Group_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','EmployeeFirstName','CardHolder_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','EmployeeMiddleName','CardHolder_Middle_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','EmployeeLastName','CardHolder_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','EmployerName','Customer_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','LOB','Policy_Originating_Source_System_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PatientFirstName','Patient_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PatientMiddleName','Patient_Middle_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PatientSSN','Patient_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PatientId','Patient_Card_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PatientDOB','Patient_Date_Of_Birth');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PatientLastName','Patient_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PayorId','CardHolder_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','PlanId','Plan_Option_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ProviderAddress1','Pharmacy_Address_Line_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ProviderAddress2','Pharmacy_Address_Line_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ProviderCity','Pharmacy_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ProviderId','Service_Provider_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ProviderName','Pharmacy_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ProviderState','Pharmacy_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ProviderZip','Pharmacy_Zipcode');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ReimbursementDate','Adjudication_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','ServiceFrom','Date_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','UserDefined1','Product_Selection_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','UserDefined2','Network_Reimbursement_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','UserDefined3','Record_Status_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','UserDefined4','Member_Group_Contract_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','UserDefined5','Contract_Option_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCPharmaClaim','UserDefined8','Patient_Responsibility_Amount');




INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDISTUHCPharma_ClaimIns', 'GDISTUHCPharma_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDISTUHCPharma_ClaimIns','GDISTUHCPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTUHCPharma_ClaimIns', 'GDISTUHCPharma_ClaimIns', 'PULL', 1, 'ftp\GDI\GDIST\tocxc\claims\UHC', 'staging\GDIST\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'UHCGDI_560_*.txt', null, 'GDIST', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDISTUHCPharma_ClaimIns', 'GDISTUHCPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\GDIST\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHCPharma_schema.xml', 'GDIST', 'UHC', 'UHCPharmaClaim', 'P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDISTUHCPharma_ClaimIns', 'GDISTUHCPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\GDIST\in\claims', 'archive\GDIST\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'UHCGDI_560_*.txt', null, 'GDIST', 'UHC', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDISTUHCPharma_ClaimIns','GDISTUHCPharma_ClaimIns','Y','Y');

