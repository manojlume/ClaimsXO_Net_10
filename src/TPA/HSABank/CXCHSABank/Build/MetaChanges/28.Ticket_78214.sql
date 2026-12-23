
-- Update pattern for HSAB AnthemDecare

update lifecycle
set pattern = 'prod_*_decare_303879_hsab_claims_*.txt'
where cycleid = 'hsabank_anthemdecare_dental_claimins'
and pattern = 'prod_*_decare_3030879_hsab_claims_*.txt'
and cyclestateseq in ('1', '3')