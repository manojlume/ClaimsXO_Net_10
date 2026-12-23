-- XO-9669: Monitor HSAB Aetna feeds for each employer separately

delete from monitor where tpaid='HSAB' and carrierid='Aetna' and pattern = 'PROD_%_Aetna_263842_HSAB_Claims_%.txt'

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_CAC888_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_JWS032_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_NCH441_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_PTL618_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)
values (null, 'PROD_SAP041_Aetna_263842_HSAB_Claims_%.txt', null, 'HSAB', 'Aetna', null, null)
