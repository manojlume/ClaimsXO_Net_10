SET QUOTED_IDENTIFIER ON
GO
 
-- delete all plans before 2016 
delete from Eligibility where TPAId='PayFlex' and  GracePeriodEndDate<'20160101'
GO
