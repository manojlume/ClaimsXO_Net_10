
-- GDI Claim Gen
delete from Lifecycle where cycleid='GDI_ClaimGen' and CycleStateSeq =1 and CarrierId='Anthem' and EIN='00B921';
update LifeCycle set CycleStateSeq = CycleStateSeq - 1  where cycleid='GDI_ClaimGen';


-- GDI Claim Gen for Reprocess
delete from Lifecycle where cycleid='GDI_RClaimGen' and CycleStateSeq =1 and CarrierId='Anthem' and EIN='00B921';
update LifeCycle set CycleStateSeq = CycleStateSeq - 1  where cycleid='GDI_RClaimGen';


--Claim Gen for LH1 Claims Re-generation
delete from Lifecycle where cycleid='GDI_ClaimReGen' and CycleStateSeq =1 and CarrierId='Anthem' and EIN='00B921';
update LifeCycle set CycleStateSeq = CycleStateSeq - 1  where cycleid='GDI_ClaimReGen';