
--UHCMedical Medical Claim Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('UHCMedicalClaim','Claim','UHCMedicalClaim');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','AdjustmentType','Correction_Reversal_Type_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ClaimNumber','Claim_Id_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ClaimReceiptType','Claim_Service_Line_Status');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ClaimRecordNum','Claim_Service_Line_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','CoIns','Coinsurance_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','Copay','Copay_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','DependencyCode','Relationship_Type_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','EIN','Member_Group_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','EmployeeFirstName','Employee_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','EmployeeMiddleName','Employee_Middle_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','EmployeeLastName','Employee_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','EmployerName','Customer_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','InNetwork','Network_Indicator');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','LOB','Policy_Originating_Source_System_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','Location','Place_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','PatientFirstName','Member_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','PatientId','Member_Card_Id');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','PatientDOB','Member_Date_of_Birth');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','PatientLastName','Member_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','PayorId','Employee_SSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','PlanId','Plan_Option_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProcedureCode','Billed_Procedure_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderAddress1','Rendering_Provider_Address_Line_1');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderAddress2','Rendering_Provider_Address_Line_2');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderCity','Rendering_Provider_City');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderId','Rendering_Provider_Tax_Identification_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderName','Rendering_Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderNum','Rendering_Provider_NPI');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderState','Rendering_Provider_State');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ProviderZip','Rendering_Provider_ZIP_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ReimbursementDate','Date_Processed');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ServiceFrom','Date_of_Service_From');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ServiceTo','Date_of_Service_Thru');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','ServiceTypeCode','Type_of_Service');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','UserDefined1','Claim_Event_Type_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','UserDefined3','Payee_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','UserDefined4','Member_Group_Contract_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','UserDefined5','Contract_Option_ID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('UHCMedicalClaim','UserDefined8','Patient_Responsibility');




INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIUHCMedical_ClaimIns', 'GDIUHCMedical_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIUHCMedical_ClaimIns','GDIUHCMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUHCMedical_ClaimIns', 'GDIUHCMedical_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\UHC', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'UHCGDI_559_*.txt', null, 'GDI', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('GDIUHCMedical_ClaimIns', 'GDIUHCMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHCMedical_schema.xml', 'GDI', 'UHC', 'UHCMedicalClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIUHCMedical_ClaimIns', 'GDIUHCMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'UHCGDI_559_*.txt', null, 'GDI', 'UHC', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIUHCMedical_ClaimIns','GDIUHCMedical_ClaimIns','Y','Y');




-- Delete old UHC meta data

delete from CXCMapMaster where MapId='UHCClaim'
delete from CXCMap where MapId='UHCClaim'
delete from FileTypeMaster where FileTypeId='GDIUHC_ClaimIns'
delete from schedule where FileTypeId='GDIUHC_ClaimIns'
delete from LifeCycle where CycleId='GDIUHC_ClaimIns'
delete from FileLifeCycle where FileTypeId='GDIUHC_ClaimIns'
