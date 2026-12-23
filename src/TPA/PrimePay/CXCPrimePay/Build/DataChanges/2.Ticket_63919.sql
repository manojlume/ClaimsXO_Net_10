 
update claim set adjustmenttype=UserDefined3, UserDefined3=null where  tpaid='PrimePay' and carrierid='CtCare' and xofilename like 'CCI_PrimePay_CCOMM_HRATPA_%' and servicetype='H' 
and userdefined3 is not null

update claim set AdjClaimNumber=SUBSTRING(SourceClaimNumber,1,12) where  tpaid='PrimePay' and carrierid='CtCare' and xofilename like 'CCI_PrimePay_CCOMM_HRATPA_%' and servicetype='H'
and SUBSTRING(SourceClaimNumber,11,2)!='00' 
and AdjClaimNumber is null

update claim set ReimbursementType='A' where  tpaid='PrimePay' and carrierid='CtCare' and xofilename like 'CCI_PrimePay_CCOMM_HRATPA_%' and servicetype='H'
and owner is null and SUBSTRING(SourceClaimNumber,11,2)!='00' and AdjustmentType='02' 
and ReimbursementType!='A'


update claim set claimnumber=SUBSTRING(SourceClaimNumber,1,10)
from claim where  tpaid='PrimePay' and carrierid='CtCare' and xofilename like 'CCI_PrimePay_CCOMM_HRATPA_%' and servicetype='H'
and len(claimnumber)>10