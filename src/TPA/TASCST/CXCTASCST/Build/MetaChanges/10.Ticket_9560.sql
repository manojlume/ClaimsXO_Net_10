--Update mapping for Notes column

update CXCMap
set ColumnName = 'Notes'
where MapId = 'TASCSTSubstantiatedTransactionGen'
and TableColumnName = 'NoteDetails'