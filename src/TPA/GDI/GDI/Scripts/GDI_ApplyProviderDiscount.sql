SET QUOTED_IDENTIFIER ON
GO


---- Carrier: Anthem, Employer: BirchHill, CoPay40: ConvenientMD, CoPay100: BirchHill Providers


-- flag as PROVNODISC for ineligible Copay amounts
update Claim set Processed = 'PROVNODISC'
where TPAId = 'GDI' 
and CarrierId = 'Anthem' 
and ServiceType = 'H' 
and EIN = '357813' 
and Processed = 'TBD'
and isnull(OrgCopay,0) not in (0, 60, 125) 
GO



-- flag as PROVNODISC for eligible Copay amount but invalid provider combination
update Claim set Processed = 'PROVNODISC'
where TPAId = 'GDI' 
and CarrierId = 'Anthem' 
and ServiceType = 'H' 
and EIN = '357813' 
and Processed = 'TBD'
and (isnull(Copay,0) = 60 and isnull(OrgCopay,0) = 60) 
and (ProviderId is null or ProviderId <> '300709677')
GO


-- flag as PROVNODISC for eligible Copay amount but invalid provider combination
update Claim set Processed = 'PROVNODISC'
where TPAId = 'GDI' 
and CarrierId = 'Anthem' 
and ServiceType = 'H' 
and EIN = '357813' 
and Processed = 'TBD'
and (isnull(Copay,0) = 125 and isnull(OrgCopay,0) = 125) 
and (ProviderId is null or ProviderId not in ( 
'020280367',
'020401481',
'203991455',
'020519727',
'020522860',
'043400668',
'020522938',
'201184704',
'201184756',
'020522032',
'222519596',
'020383487',
'020222150',
'208146980',
'043578297',
'454732236',
'020501547',
'770618679',
'465568612',
'474590481',
'621823382',
'463464240',
'463885261',
'262382365',
'461084049',
'020276210',
'900975592'
))
GO



-- discount Copay for eligible Copay amt with valid provider combination
update Claim set CoPay = 40
where TPAId = 'GDI'
and CarrierId = 'Anthem'
and ServiceType = 'H'
and EIN = '357813' 
and Processed = 'TBD'
and (isnull(Copay,0) = 60 and isnull(OrgCopay,0) = 60)
and ProviderId = '300709677'
GO


-- discount Copay for eligible Copay amt with valid provider combination
update Claim set CoPay = 100
where TPAId = 'GDI'
and CarrierId = 'Anthem'
and ServiceType = 'H'
and EIN = '357813' 
and Processed = 'TBD'
and (isnull(Copay,0) = 125 and isnull(OrgCopay,0) = 125)
and ProviderId in 
(
'020280367',
'020401481',
'203991455',
'020519727',
'020522860',
'043400668',
'020522938',
'201184704',
'201184756',
'020522032',
'222519596',
'020383487',
'020222150',
'208146980',
'043578297',
'454732236',
'020501547',
'770618679',
'465568612',
'474590481',
'621823382',
'463464240',
'463885261',
'262382365',
'461084049',
'020276210',
'900975592'
)
GO





