
--HPHC Pharma Claims Mapping
update cxcmap set tablecolumnname='ClaimRecordNum' where mapid='HPPHARMACLAIM' and  columnname='Claim_Sequence_Number'
update cxcmap set tablecolumnname='EIN' where mapid='HPPHARMACLAIM' and  columnname='HPHC_Account_Number'
update cxcmap set tablecolumnname='GroupId' where mapid='HPPHARMACLAIM' and  columnname='External_Account_ID'
delete from cxcmap where  mapid='HPPHARMACLAIM' and  TableColumnName='Notes' and columnname='Relationship_to_Subscriber_Description'  
