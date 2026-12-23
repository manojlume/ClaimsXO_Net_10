   
-- Generate Transaction file for Substantiated Transactions
update LifeCycle set Pattern ='Clarity_MAT_*.csv' where  CycleId='Clarity_Substantiated_TransactionsGen' and Pattern ='Clarity_MAT_*.psv'
 
