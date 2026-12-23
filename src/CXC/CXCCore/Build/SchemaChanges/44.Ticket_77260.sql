
-- change datatype from small money to money

ALTER TABLE Claim
ALTER COLUMN OrgCopay money;

ALTER TABLE Claim
ALTER COLUMN OrgDeductible money;

ALTER TABLE Claim
ALTER COLUMN OrgCoins money;
