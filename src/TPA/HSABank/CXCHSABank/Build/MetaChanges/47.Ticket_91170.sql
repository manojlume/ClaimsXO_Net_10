insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)  
values (null, 'PROD_%_EyeMed_895452_HSAB_Claims_%.csv', null, 'HSAB', 'EYEMED', null, 3)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)  
values (null, 'PROD_Luminare_463015_HSAB_Claims_%.txt', null, 'HSAB', 'LUMINARE', null, null)

insert into monitor(weekflag, pattern, dayofweek, tpaid, carrierid, servicetype, dayofmonth)  
values (null, 'PROD_%_MODAHealth_886435_HSAB_Claims_%.csv', null, 'HSAB', 'MODAHEALTH', null, null)


update monitor set weekflag = null where tpaid='HSAB' and carrierid='AnthemDecare'
