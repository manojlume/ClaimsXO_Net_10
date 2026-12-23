----Consolidated Claim flags
update Flag set [Type]='Filtered' where TPAId='PayFlex' and Name='XINVGRP' and AppliesTo='ConsolidatedClaim';
update Flag set [Type]='Filtered' where TPAId='PayFlex' and Name='XNOSUBSTANT' and AppliesTo='ConsolidatedClaim';