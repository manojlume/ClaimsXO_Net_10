


--Metadata for HQYV5 Eligibility insert
delete from CXCMap where MapId='HQYV5EligibilityFilter' and TableColumnName = 'TPASubscriberId' and ColumnName = 'CUMBID';
delete from CXCMap where MapId='HQYV5EligibilityFilter' and TableColumnName = 'UserDefined1' and ColumnName = 'DebitCardSubstantiation';
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HQYV5EligibilityFilter', 'UserDefined1', 'MemberAccountId');