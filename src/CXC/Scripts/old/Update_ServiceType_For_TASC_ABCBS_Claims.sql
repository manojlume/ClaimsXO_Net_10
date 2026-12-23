
  SET QUOTED_IDENTIFIER ON
  GO

  
  -- this should take care of future N and A
  update claim set ServiceCode=ServiceType, ServiceType='H' where tpaid='TASC' and carrierid='ABCBS'
  and EIN='276531689' and servicetype='P' and ISNULL(coins,0)!=0
  and Processed is null

  GO	
  
  -- this should take care of future R
  update claim set  ServiceCode=ServiceType, ServiceType='H' 
  where ID in ( select Id from Claim a 
				where tpaid='TASC' 
				and carrierid='ABCBS'
				and EIN='276531689' 
				and servicetype='P' 
				and ReimbursementType='R'
				and Processed is null 
				and exists (select * from Claim b  
							  where b.tpaid='TASC' 
							  and b.carrierid='ABCBS'
							  and b.EIN='276531689' 
							  and b.servicetype='H'
							  and b.ClaimNumber=a.ClaimNumber 
							  and b.ClaimRecordNum=a.ClaimRecordNum)
				)					
  GO							  
				  
  
  
  