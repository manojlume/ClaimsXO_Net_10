SET QUOTED_IDENTIFIER ON
GO
 
-- update EIN in Eligibility to remove all hypens
update Eligibility
set EIN = REPLACE(EIN, '-', '') from Eligibility
GO
