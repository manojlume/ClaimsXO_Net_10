-- XO-9670: Monitor missing BCBSSC, DDKS, and AnthemElevance claim feeds

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_NationalAlliance_904533_HSAB_Claims_%.txt', null, 'HSAB', 'BCBSSC', null, null)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_%_DDKS_521306_HSAB_DEN_Claims_%.txt', null, 'HSAB', 'DeltaDentalKS', null, null)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_%_Anthem_699086_HSAB_Claims_%.txt', null, 'HSAB', 'Anthem', 'V', null)
