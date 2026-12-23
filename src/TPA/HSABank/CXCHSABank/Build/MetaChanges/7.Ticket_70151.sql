
-- Update TableColumnName EIN to UserDefined1 for HSABankEligibilityFilter
UPDATE CXCMap
SET TableColumnName = 'UserDefined1'
WHERE MapId = 'HSABankEligibilityFilter'
AND ColumnName = 'EmployerId'