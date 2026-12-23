
-- Update mapping for split amount fields so that we can preserve the original values coming in from the input claim feeds for DDMN, DDVA and Luminare.

update CXCMap set TableColumnName = 'Deductible'
where MapId = 'DeltaDentalVAClaim'
and TableColumnName = 'OrgDeductible'
and ColumnName = 'Deductible_Amount'

update CXCMap set TableColumnName = 'Deductible'
where MapId = 'DeltaDentalMNClaim'
and TableColumnName = 'UserDefined1'
and ColumnName = 'Deductible_Amount'

update CXCMap set TableColumnName = 'Coins'
where MapId = 'DeltaDentalMNClaim'
and TableColumnName = 'UserDefined2'
and ColumnName = 'Coinsurance_Amount'

update CXCMap set TableColumnName = 'Copay'
where MapId = 'HSAB_LuminareClaim'
and TableColumnName = 'OrgCopay'
and ColumnName = 'Copay_Amount'

update CXCMap set TableColumnName = 'Deductible'
where MapId = 'HSAB_LuminareClaim'
and TableColumnName = 'OrgDeductible'
and ColumnName = 'Deductible_Amount'

update CXCMap set TableColumnName = 'Coins'
where MapId = 'HSAB_LuminareClaim'
and TableColumnName = 'OrgCoins'
and ColumnName = 'Coinsurance_Amount'