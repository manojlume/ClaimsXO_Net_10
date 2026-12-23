----Debit Card Transaction flags
update Flag set [Desc]='Transaction is now past Plan End' where TPAId='PayFlex' and Name='OLDTRAN' and AppliesTo='Transaction';

 