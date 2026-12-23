--update mapping of DeniedAmount for HSAB Ameritas Dental claims

update CXCMap
set TableColumnName = 'NotCovered'
where MapId = 'AmeritasDentalClaim'
and ColumnName = 'DENIEDAMOUNT'
and TableColumnName = 'UserDefined1'