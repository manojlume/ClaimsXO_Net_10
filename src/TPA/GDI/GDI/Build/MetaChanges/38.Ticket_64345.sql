 update lifecycle set pattern='MGRP*.csv' where tpaid='GDI' and CycleId like 'GDIAnthemMEABT_ClaimIns' and pattern='GRP*.csv'
 update lifecycle set pattern='SGRP*.csv' where tpaid='GDI' and CycleId like 'GDIAnthemWithSG_ClaimIns' and pattern='GRP*.csv'
