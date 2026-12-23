update claim set PayTheProvider = null 
where TPAId = 'GDI'
and PayTheProvider is not null
and ServiceType <> 'H'

