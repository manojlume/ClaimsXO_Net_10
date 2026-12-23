--Deleting CXCMap mapping for PatientDOB as its not required. 
delete from CXCMap
where MapId = 'CollectiveHealthClaim'
and TableColumnName = 'PatientDOB'
and ColumnName = 'PatientBirthDate'

-- Deleting CollectiveHealthClaimLine mapping 
delete from CXCMapMaster
where MapId = 'CollectiveHealthClaimLine'

delete from CXCMap
where MapId = 'CollectiveHealthClaimLine'

-- Updating ColumnName from ProviderName1 to RenderingProviderName and also updaing tableColumnName from ProviderLastName to RenderingProviderLastName
update CXCMap
set ColumnName = 'RenderingProviderName',
TableColumnName = 'RenderingProviderLastName'
where MapId = 'CollectiveHealthClaim'
and TableColumnName ='ProviderLastName'
and ColumnName = 'ProviderName1'

-- Combining CollectiveHealthClaimLine mapping with CollectiveHealthClaim rather than keeping it separate
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ClaimRecordNum','ClaimExternalLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ServiceFrom','ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Notes','Remarks');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AdjClaimNumber','OrigSourceId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','TypeOfService','LineType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AdjustmentType','AdjustmentType');             
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','ProcedureCode','ProcedureData_Code');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AmtCharged','BilledAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AmtPaid','PlanPaidAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Deductible','AppliedToDeductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Copay','CopayAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','Coins','CoInsuranceAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','TotalPatientLiability','PatientResponsibilityAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','AmtAllowed','EligibleAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CollectiveHealthClaim','UserDefined1','AfterDiscountAmount');

-- Updating File naming convention and extension for Collective Health
update LifeCycle
Set Pattern = 'PROD_MED_CollectiveHealth_349332_HSAB_Claims_*.txt'
where TPAId = 'HSAB'
and CarrierId = 'CollHlth'
and CycleId = 'HSABank_CollHlth_ClaimIns'
and Pattern = 'HSABank_CollHlth_Claim_*.psv'