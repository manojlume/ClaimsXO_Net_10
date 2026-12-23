 
update claim set OrgReimbursementType=ReimbursementType, ReimbursementType='R' where  tpaid='PrimePay' and carrierid='CtCare' and xofilename like 'CCI_PrimePay_CCOMM_HRATPA_%' and servicetype='H'
and AdjustmentType='91' 
and ReimbursementType='N'


update claim set Copay=-Copay, Deductible=-Deductible, coins=-Coins where  tpaid='PrimePay' and carrierid='CtCare' and xofilename like 'CCI_PrimePay_CCOMM_HRATPA_%' and servicetype='H'
and AdjustmentType='91' and OrgReimbursementType='N'
and (isnull(copay,0)>0 or  isnull(Deductible,0)>0 or  isnull(coins,0)>0)
