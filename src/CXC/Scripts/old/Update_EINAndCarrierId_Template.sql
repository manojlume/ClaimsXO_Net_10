
--  update EIN based on Group ID 
--  for BCBSIL, BCBSMA, CarolinaCare, CoxHealth, DeltaDentalAR, GHlthCoop, HlthPlus, Humana, UHCRV, Unity, Wellmrk
--------------------------------------
update Claim set GroupId=EIN, EIN =   
							   (select EIN from GroupMap b   
							   where b.TPAId=Claim.TPAId   
							   and b.GroupId=Claim.EIN)  
where TPAId='TASC' 
and CarrierId='CarolinaCare'  -- update this
--and serviceType='H'   -- uncomment this if reqiuired
and EIN='540572' -- update this
--and  Processed in ('INVPART')
and exists (select EIN from GroupMap b   
           where b.TPAId=Claim.TPAId   
           and b.GroupId=Claim.EIN)  
           


           
           
--  update Carrier ID based on EIN 
--  for BCBSTX, BCBSOK, MedMutOH
--------------------------------------        
update Claim set CarrierId=   
                         (select distinct CarrierId from Participant b   
                         where b.SenderId=Claim.TPAId   
                         and b.EIN=Claim.EIN)  
where TPAId='TASC' 
and CarrierId='CarolinaCare'   -- update this
--and serviceType='H'  -- uncomment this if reqiuired
and EIN='341000772' -- update this
--and  Processed in ('INVPART')
and exists (select CarrierId from Participant b   
                 where b.SenderId=Claim.TPAId   
                 and b.EIN=Claim.EIN)  
           