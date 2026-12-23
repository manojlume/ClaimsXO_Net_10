
--update cxc mapping for Service_Provider_Name and Billing_Provider_Name
update CXCMap
set ColumnName = 'Service_Provider_Name'
where MapId = 'HSAB_LuminareClaim'
and ColumnName = 'Billing_Provider_Name'
and TableColumnName = 'ProviderName'

update CXCMap
set ColumnName = 'Billing_Provider_Name'
where MapId = 'HSAB_LuminareClaim'
and ColumnName = 'Employer_Client_Group'
and TableColumnName = 'UserDefined1'

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_LuminareClaim','UserDefined8','Employer_Client_Group');