 
update claim set OrgReimbursementType=ReimbursementType, ReimbursementType='R' where  tpaid='GDI' and carrierid='CtCare' and xofilename like 'CCI_GDI_CCOMM_HRATPA_EDL_%' and servicetype='H'
and AdjustmentType='91' 
and ReimbursementType='N'

 
update claim set Copay=-Copay, Deductible=-Deductible, coins=-Coins where  tpaid='GDI' and carrierid='CtCare' and xofilename like 'CCI_GDI_CCOMM_HRATPA_EDL_%' and servicetype='H'
and AdjustmentType='91' and OrgReimbursementType='N'
and (isnull(copay,0)>0 or  isnull(Deductible,0)>0 or  isnull(coins,0)>0)
