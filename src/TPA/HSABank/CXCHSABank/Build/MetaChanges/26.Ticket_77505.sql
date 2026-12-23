
-- Alert for missing feeds
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_CIGNA_538332_HSAB_Claims_%.txt', null, 'HSAB', 'Cigna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_MED_CollectiveHealth_349332_HSAB_Claims_%.txt', null, 'HSAB', 'CollHlth', 'H', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (1, 'PROD_RX_CollectiveHealth_349332_HSAB_Claims_%.txt', null, 'HSAB', 'CollHlth', 'P', null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_%_Kaiser_374512_HSAB_Claims_%.txt', null, 'HSAB', 'KP', null, null)

