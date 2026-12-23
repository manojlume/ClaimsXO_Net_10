alter table Feed add LastInsertedDateTime datetime not null default (getdate());
update Feed set LastInsertedDateTime = dateadd(hour, 3,  convert(varchar,CrossoverDate,23)) where TPAId='PayFlex' ;

 