SET QUOTED_IDENTIFIER ON
GO

UPDATE Claim
   SET  PayorId =
				(
					SELECT DISTINCT   MemberSSN	FROM MemberMap b
					WHERE b.TPAId = Claim.TPAId
				    AND CarrierId = 'CtCare'
					AND b.MemberId = Claim.SubscriberId
				),
		PatientSSN = CASE 
						WHEN(RIGHT(dbo.decryptvalue(patientid),2) = '00')
						THEN
							(
								SELECT DISTINCT   MemberSSN	FROM MemberMap b
								WHERE b.TPAId = Claim.TPAId
								AND CarrierId = 'CtCare'
								AND b.MemberId = Claim.SubscriberId
							)
						ELSE PatientSSN
						END,
        EmployeeFirstName = CASE
                              WHEN(dbo.decryptValue(EmployeeFirstName) = '' AND dbo.decryptValue(EmployeeLastName) = '')
                              THEN
								(
									SELECT DISTINCT FirstName
									FROM MemberMap b
									WHERE b.TPAId = Claim.TPAId
									AND CarrierId = 'CtCare'
									AND b.MemberId = Claim.SubscriberId
								)
                              ELSE EmployeeFirstName
							  END,
        EmployeeMiddleName = CASE
                               WHEN(dbo.decryptValue(EmployeeFirstName) = '' AND dbo.decryptValue(EmployeeLastName) = '')
                               THEN
								(
									SELECT DISTINCT MiddleName
									FROM MemberMap b
									WHERE b.TPAId = Claim.TPAId
									AND CarrierId = 'CtCare'
									AND b.MemberId = Claim.SubscriberId
								)
                               ELSE EmployeeMiddleName
							   END,
        EmployeeLastName = CASE
                             WHEN(dbo.decryptValue(EmployeeFirstName) = ''   AND dbo.decryptValue(EmployeeLastName) = '')
                             THEN
								(
									SELECT DISTINCT LastName
									FROM MemberMap b
									WHERE b.TPAId = Claim.TPAId
								    AND CarrierId = 'CtCare'
									AND b.MemberId = Claim.SubscriberId
								)
                             ELSE EmployeeLastName
                             END,
		Processed =  'INVPART',
        ProcessedDate =  NULL
      WHERE Processed = 'NOPART'
      AND TPAId = 'PrimePay'
      AND CarrierId = 'CtCare'
	  AND servicetypecode = 'UBH'
	  AND serviceType = 'H'
      AND dbo.decryptValue(PayorId) = ''
AND EXISTS
(
    SELECT MemberSSN
    FROM MemberMap b
    WHERE b.TPAId = Claim.TPAId
    AND b.MemberId = Claim.SubscriberId
);