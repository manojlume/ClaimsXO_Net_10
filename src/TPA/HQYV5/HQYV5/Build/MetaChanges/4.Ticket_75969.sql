


-- Insert HQYV5 Carriers Claim.
delete from CXCMap where MapId='HQYV5CarrierClaim' and TableColumnName='TotalPatientLiability' and ColumnName='PatientResponsibility';
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','TotalPatientLiability','TotalOutOfPocketAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','OtherPR','FSAOnlyAmount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5CarrierClaim','QME', 'ExpenseTypeId');






