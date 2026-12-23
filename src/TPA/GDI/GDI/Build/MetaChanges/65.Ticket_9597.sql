update CXCMap
set 
    TableColumnName = 'Deductible',
    ColumnName = 'Deductible'
where 
    MapId = 'GDICignaClaim' 
    and TableColumnName = 'TotalPatientLiability';