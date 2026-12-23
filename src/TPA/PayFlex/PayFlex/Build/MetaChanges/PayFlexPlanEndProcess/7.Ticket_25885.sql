----ConsolidatedClaims flags
update Flag set [Desc]='Claim is now past Plan End' where TPAId='PayFlex' and Name='OLD' and AppliesTo='ConsolidatedClaim';

 

 