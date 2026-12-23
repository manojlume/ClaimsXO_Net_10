update monitor set weekflag = 0 where tpaid='GDI' and carrierid='Aetna' and servicetype='P' and dayofweek=6 and weekflag is null;
delete from monitor where tpaid='GDI' and carrierid='Ctcare' and servicetype is null and pattern='CTCARE_CONV_%.csv'and dayofweek=6 and weekflag is null;
insert into monitor (tpaid, carrierid, servicetype, pattern, dayofweek) values ('GDI', 'UB', 'H', 'Ultra_Claim_%.csv', 6);
insert into monitor (tpaid, carrierid, servicetype, pattern, dayofweek) values ('GDI', 'UHC', 'H', 'UHCGDI_559_%.txt', 4);
insert into monitor (tpaid, carrierid, servicetype, pattern, dayofweek) values ('GDI', 'UHC', 'P', 'UHCGDI_560_%.txt', 4);
