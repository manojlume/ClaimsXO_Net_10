UPDATE dbo.CXCMap
SET TableColumnName = 'Id'
WHERE MapId = 'GDIALGClaimsImport'
  AND TableColumnName = 'ExternalClaimNumberwithServiceCategoryCode'
  AND ColumnName = 'ExternalClaimNumber';

UPDATE dbo.CXCMap
SET TableColumnName = 'ClaimNumber'
WHERE MapId = 'GDIALGClaimsImport'
  AND TableColumnName = 'Id'
  AND ColumnName = 'TrackingNumber';