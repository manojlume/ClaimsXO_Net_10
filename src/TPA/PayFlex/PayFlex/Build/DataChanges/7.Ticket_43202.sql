UPDATE Claim SET CarrierId='DELTADENTALGA' WHERE TPAId='payflex' and CarrierId='DELTADENGA'; 
UPDATE ConsolidatedClaim  SET CarrierId='DELTADENTALGA' WHERE TPAId='payflex' and CarrierId='DELTADENGA'; 
UPDATE Feed SET CarrierId='DELTADENTALGA' WHERE TPAId='payflex' and CarrierId='DELTADENGA'; 
UPDATE SubstantiatedTransaction  SET CarrierId='DELTADENTALGA' WHERE TPAId='payflex' and CarrierId='DELTADENGA'; 


UPDATE Claim SET CarrierId='DELTADENTALMA' WHERE TPAId='payflex' and CarrierId='DELTADENMA'; 
UPDATE ConsolidatedClaim  SET CarrierId='DELTADENTALMA' WHERE TPAId='payflex' and CarrierId='DELTADENMA'; 
UPDATE Feed SET CarrierId='DELTADENTALMA' WHERE TPAId='payflex' and CarrierId='DELTADENMA'; 
UPDATE SubstantiatedTransaction  SET CarrierId='DELTADENTALMA' WHERE TPAId='payflex' and CarrierId='DELTADENMA'; 


UPDATE Claim SET CarrierId='DELTADENTALMN' WHERE TPAId='payflex' and CarrierId='DELTADENMN'; 
UPDATE ConsolidatedClaim  SET CarrierId='DELTADENTALMN' WHERE TPAId='payflex' and CarrierId='DELTADENMN'; 
UPDATE Feed SET CarrierId='DELTADENTALMN' WHERE TPAId='payflex' and CarrierId='DELTADENMN'; 
UPDATE SubstantiatedTransaction  SET CarrierId='DELTADENTALMN' WHERE TPAId='payflex' and CarrierId='DELTADENMN'; 



---------------------------------------------------------------------------------------
--------------------- Run following sqls on extract db --------------------------------
---------------------------------------------------------------------------------------

-- use xos_portal

--update CarrierData set CarrierId = 'DELTADENTALGA' where CarrierId = 'DELTADENGA'
--update CarrierData set CarrierId = 'DELTADENTALMA' where CarrierId = 'DELTADENMA'
--update CarrierData set CarrierId = 'DELTADENTALMN' where CarrierId = 'DELTADENMN'

--update ClaimsAuditReportFeedsData set CarrierId = 'DELTADENTALGA' where CarrierId = 'DELTADENGA'
--update ClaimsAuditReportFeedsData set CarrierId = 'DELTADENTALMA' where CarrierId = 'DELTADENMA'
--update ClaimsAuditReportFeedsData set CarrierId = 'DELTADENTALMN' where CarrierId = 'DELTADENMN'

--update FeedsData set CarrierId = 'DELTADENTALGA' where CarrierId = 'DELTADENGA'
--update FeedsData set CarrierId = 'DELTADENTALMA' where CarrierId = 'DELTADENMA'
--update FeedsData set CarrierId = 'DELTADENTALMN' where CarrierId = 'DELTADENMN'

--update SubstantiatedTransactionsData set CarrierId = 'DELTADENTALGA' where CarrierId = 'DELTADENGA'
--update SubstantiatedTransactionsData set CarrierId = 'DELTADENTALMA' where CarrierId = 'DELTADENMA'
--update SubstantiatedTransactionsData set CarrierId = 'DELTADENTALMN' where CarrierId = 'DELTADENMN'