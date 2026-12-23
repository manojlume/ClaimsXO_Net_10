--Luminare Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_LuminareClaim','Claim','HSAB_LuminareClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','AdjustmentType','Adjudication_Status_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','AmtCharged','Billed_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','AmtPaid','Amount_Paid_By_Plan');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ClaimNumber','Claim_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ClaimRecordNum','Claim_Line_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','DependencyCode','Member_Person_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','DivisionId','Employer_Division_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','EmployerName','Employer_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','GroupId','Employer_No');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','InNetwork','Network_Flag');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','Location','Employer_Location_Group');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','OrgDeductible','Deductible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','OrgCoins','Coinsurance_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','OrgCopay','Copay_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientFirstName','Member_First_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientLastName','Member_Last_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientId','Alternate_Member_ID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PatientSSN','Member_SSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PayorId','Subscriber_SSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','PlanId','Plan_Type_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProcedureCode','Procedure_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderAddress1', 'Service_Provider_Address1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderAddress2', 'Service_Provider_Address2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderCity', 'Service_Provider_City');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderId', 'Billing_Provider_TIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderName','Billing_Provider_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderNum','Billing_Provider_NPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderState','Service_Provider_State');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ProviderZip','Service_Provider_Zip');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ReimbursementDate','Claim_Paid_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ServiceFrom', 'Service_From_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ServiceTo', 'Service_To_Date');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','ServiceTypeCode', 'Claim_Type');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','SubscriberId', 'Alternate_ID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','TotalPatientLiability', 'Pt_Responsibility_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined1', 'Employer_Client_Group');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined2', 'Employer_Parent_Group');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined3', 'Ineligible_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined4', 'Plan_Limit_Exclusion');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined5', 'Primary_Carrier_Payment');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'Luminare', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_Luminare_ClaimIns','HSABank_Luminare_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Luminare', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Luminare_463015_HSAB_Claims_*.txt', null, 'HSAB', 'Luminare', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Luminare_schema.xml', 'HSAB', 'Luminare', 'HSAB_LuminareClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_Luminare_ClaimIns', 'HSABank_Luminare_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_Luminare_463015_HSAB_Claims_*.txt', null, 'HSAB', 'Luminare', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_Luminare_ClaimIns','HSABank_Luminare_ClaimIns','Y','Y');
