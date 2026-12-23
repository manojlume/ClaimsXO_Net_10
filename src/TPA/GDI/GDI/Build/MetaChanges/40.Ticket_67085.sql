
--GDI UHCMedical Medical Claim Mapping change
update CXCMap set ColumnName ='Claim_Event_Type_Code' where Mapid='UHCMedicalClaim' and TableColumnName='AdjustmentType'
update CXCMap set ColumnName ='Total_Penalty_Amount' where Mapid='UHCMedicalClaim' and TableColumnName='UserDefined1'
