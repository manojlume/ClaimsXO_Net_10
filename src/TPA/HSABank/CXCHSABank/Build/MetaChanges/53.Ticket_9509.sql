--Reset DayofWeek in the expected schedule for Anthem Decare.
--The reason is currently we run the Monitor Feeds workflow only on Friday evenings. And so it does not matter what day of the week the feed is expected. 
--Hence, to keep it consistent with the rest of the carriers for HSAB we are resetting the dayOfWeek.
--As part of this, also updating the filename of Anthem Decare to have '%' instead of '*' in the monitor table so that its consistent with other carriers.


update Monitor
set dayofweek = NULL, pattern = 'prod_%_decare_303879_hsab_claims_%.txt'
where tpaid = 'HSAB'
and carrierid = 'AnthemDecare'
and pattern = 'prod_*_decare_303879_hsab_claims_*.txt'
and dayofweek = 2