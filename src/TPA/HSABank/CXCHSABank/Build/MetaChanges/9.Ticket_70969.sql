
-- Update ColumnName and TableColumnName to RenderingProviderLastName for DeltaDentalVAClaim column Provider Name

Update CXCMap
SET ColumnName = 'Rendering_Provider_Last_Name',
TableColumnName = 'RenderingProviderLastName'
WHERE MapId = 'DeltaDentalVAClaim'
AND TableColumnName = 'ProviderName'
AND ColumnName = 'Provider_Name'