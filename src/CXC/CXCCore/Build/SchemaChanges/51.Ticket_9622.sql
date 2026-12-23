
--Add Index(es) to optimize the query to retrieve Unsubstantiated Txns and Coverage Period for Participant in HQY DB

CREATE NONCLUSTERED INDEX IDX_Eligibility_SSNEINCoveragePeriodCovering
ON dbo.Eligibility
(
    TPAId,
    SubscriberSSN,
    BenefitEffectiveDate,
    GracePeriodEndDate
)
INCLUDE
(
    EIN,
    BenefitTermDate,
    PlanType
);
GO
 

CREATE NONCLUSTERED INDEX IDX_EINSSNTranDateCoveringDT
ON dbo.DebitCardTransaction
(
    TPAId,
	EIN,
    ParticipantSSN,
    TransactionDate
)
INCLUDE
(
    Id,
    TPAParentTransactionId,
    TPATransactionId,
    Channel,
    Amt,
    ProviderName
)
WHERE Status = 'TOBESUBSTANTIATED';
GO
