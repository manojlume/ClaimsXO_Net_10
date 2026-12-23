--Add monitor for DDCA and DDPA

insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_CCS618_DeltaDentalCA_113955_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalCA', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_SAP041_DeltaDentalCA_113955_HSAB_Claims_%.txt', null, 'HSAB', 'DeltaDentalCA', null, null)