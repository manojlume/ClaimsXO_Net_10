--Aetna medical claim insert
update CXCMap set TableColumnName = 'Coins' where MapId='AetnaWeeklyMedicalDentalClaim' and TableColumnName='OrgCoins' and ColumnName = 'CoinsuranceAmount'
update CXCMap set TableColumnName = 'Copay' where MapId='AetnaWeeklyMedicalDentalClaim' and TableColumnName='OrgCopay' and ColumnName = 'CopayAmount'
update CXCMap set TableColumnName = 'Deductible' where MapId='AetnaWeeklyMedicalDentalClaim' and TableColumnName='OrgDeductible' and ColumnName = 'DeductibleAmount'


--UHC medical claim insert
update CXCMap set TableColumnName = 'Coins' where MapId='HSAB_UHCMedicalClaim' and TableColumnName='OrgCoins' and ColumnName = 'CoInsurance_Amount'
update CXCMap set TableColumnName = 'Copay' where MapId='HSAB_UHCMedicalClaim' and TableColumnName='OrgCopay' and ColumnName = 'Copay_Amount'
update CXCMap set TableColumnName = 'Deductible' where MapId='HSAB_UHCMedicalClaim' and TableColumnName='OrgDeductible' and ColumnName = 'Applied_To_Deductible'

