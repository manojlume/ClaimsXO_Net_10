SET QUOTED_IDENTIFIER ON
GO


update Claim  set TargetSystem='Legacy' , Processed='HANDLED', ProcessedDate=GetDate()
where TPAId='TASC'
and CarrierId='WELLMRK'
and EIN = '426040432'
and Processed is null
and (PayTheProvider is null or PayTheProvider='0')
GO





update Claim  set TargetSystem='Legacy' , Processed='HANDLED', ProcessedDate=GetDate()
where TPAId='TASC'
and CarrierId='WELLMRK'
and EIN = '426005379'
and (
	(dbo.DecryptValue(PatientFirstName)='ANGELA' and dbo.DecryptValue(PatientLastName)='BENSHOOF' and dbo.DecryptValue(EmployeeFirstName)='STEVE' ) 
or  (dbo.DecryptValue(PatientFirstName)='JACK' and dbo.DecryptValue(PatientLastName)='LOYNACHAN' and dbo.DecryptValue(EmployeeFirstName)='JACK') 
or  (dbo.DecryptValue(PatientFirstName)='JUDY' and dbo.DecryptValue(PatientLastName)='LOYNACHAN' and dbo.DecryptValue(EmployeeFirstName)='JACK') 
or  (dbo.DecryptValue(PatientFirstName)='TERRI' and dbo.DecryptValue(PatientLastName)='MILLER' and dbo.DecryptValue(EmployeeFirstName)='TERYL') 
or  (dbo.DecryptValue(PatientFirstName)='MAX' and dbo.DecryptValue(PatientLastName)='NEWBURY' and dbo.DecryptValue(EmployeeFirstName)='ANN') 
or  (dbo.DecryptValue(PatientFirstName)='MICHELLE' and dbo.DecryptValue(PatientLastName)='SELLERS' and dbo.DecryptValue(EmployeeFirstName)='JOHN') 
or  (dbo.DecryptValue(PatientFirstName)='TAWNYE' and dbo.DecryptValue(PatientLastName)='GIBSON' and dbo.DecryptValue(EmployeeFirstName)='JAYSON') 
or  (dbo.DecryptValue(PatientFirstName)='LOGAN' and dbo.DecryptValue(PatientLastName)='SILLIMAN' and dbo.DecryptValue(EmployeeFirstName)='LOGAN') 
or  (dbo.DecryptValue(PatientFirstName)='COURTNIE' and dbo.DecryptValue(PatientLastName)='SILLIMAN' and dbo.DecryptValue(EmployeeFirstName)='LOGAN' )
or  (dbo.DecryptValue(PatientFirstName)='CHARLES' and dbo.DecryptValue(PatientLastName)='JOHNSON' and dbo.DecryptValue(EmployeeFirstName)='CHARLES') --both Sr and Jr
or  (dbo.DecryptValue(PatientFirstName)='CAROLYN' and dbo.DecryptValue(PatientLastName)='JOHNSON' and dbo.DecryptValue(EmployeeFirstName)='CHARLES') 
or  (dbo.DecryptValue(PatientFirstName)='CASSIE' and dbo.DecryptValue(PatientLastName)='JOHNSON' and dbo.DecryptValue(EmployeeFirstName)='CHARLES') 
or  (dbo.DecryptValue(PatientFirstName)='ANN' and dbo.DecryptValue(PatientLastName)='NEWBURY' and dbo.DecryptValue(EmployeeFirstName)='ANN') 
)
and Processed is null

GO




update Claim  set TargetSystem='Legacy' , Processed='TBD'
where TPAId='TASC'
and CarrierId='WELLMRK'
and EIN in ( '426040432', '426005379')
and Processed is null
GO