-- Adding mapping for AdjustmentType and deleting ReimbursementType mapping to fix the issue of ReimbursementType getting set as Null instead of N for UHC claims

Delete CXCMap
Where MapId = 'HSAB_UHCMedicalClaim'
And TableColumnName = 'ReimbursementType'
And ColumnName = 'Adjustment_Type'

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','AdjustmentType','Adjustment_Type');