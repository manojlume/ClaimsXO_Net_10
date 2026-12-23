update ConsolidatedClaim set SourceClaimNumber = substring(claimnumber, 1, len(claimnumber)-4) + '-' + substring(claimnumber, len(claimnumber)-3, len(claimnumber));
