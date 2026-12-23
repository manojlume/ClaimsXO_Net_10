SET QUOTED_IDENTIFIER ON
GO
update ConsolidatedClaim set GroupId = EIN, EIN =   
                         (select EIN from GroupMap gm   
                         where gm.TPAId = ConsolidatedClaim.TPAId   
                         and gm.GroupId  =ConsolidatedClaim.EIN) 
                                 
where TPAId ='PayFlex' 
and CrossoverDate >='20160101' 
and Status ='INVGRP' 
and exists (select EIN from GroupMap gm 
             where gm.TPAId = ConsolidatedClaim.TPAId   
             and gm.GroupId = ConsolidatedClaim.EIN) 
GO
