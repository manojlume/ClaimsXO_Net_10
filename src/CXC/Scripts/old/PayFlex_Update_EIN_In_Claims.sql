SET QUOTED_IDENTIFIER ON
GO
update Claim set EIN = (select distinct EIN from ConsolidatedClaim cc   
                        where cc.TPAId = Claim.TPAId 
						and cc.Status ='INVGRP' 
                        and cc.CarrierId = Claim.CarrierId and cc.Channel = Claim.ServiceType 
						and cc.ClaimNumber = Claim.ClaimNumber 
						and cc.EIN <> Claim.EIN
                        and exists (select EIN from GroupMap gm   
                                    where gm.TPAId = cc.TPAId   
                                    and gm.EIN = cc.EIN) ) 
where TPAId = 'PayFlex' 
and CrossoverDate >='20160101' 
and Processed = 'CONSOLIDATED' 
and exists (select EIN from ConsolidatedClaim cc 
            where cc.TPAId = Claim.TPAId 
			and cc.Status ='INVGRP'
            and cc.CarrierId = Claim.CarrierId and cc.Channel = Claim.ServiceType 
			and cc.ClaimNumber = Claim.ClaimNumber
			and cc.EIN <> Claim.EIN 			
            )         
GO
