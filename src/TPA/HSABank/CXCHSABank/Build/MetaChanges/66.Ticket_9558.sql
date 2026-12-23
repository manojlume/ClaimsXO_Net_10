
--Remove the existing monitor for general Cigna feed monitoring
Delete from monitor
where tpaid = 'HSAB'
and carrierid = 'Cigna'

--Add monitor for CIGNA Medical and Dental feeds for employer ICR
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_ICR156_CIGNA_538332_HSAB_Claims_%.txt', null, 'HSAB', 'Cigna', null, null)
insert into monitor(weekflag, pattern, dayofweek, tpaid,carrierid, servicetype, dayofmonth)  values (null, 'PROD_ICR156_CIGNA_538332_HSAB_DEN_Claims_%.txt', null, 'HSAB', 'Cigna', null, null)