update LifeCycle
set CycleEndPoint = 'archive\GDI\out\claims'
where CycleId = 'GDI_ALGClaimGen' 
	  and CycleStateSeq=3
	  and CycleState='ARCHIVE'
      and CycleEndPoint = 'archive\GDI\out\ALG'

update LifeCycle
set CycleEndPoint = 'archive\GDI\out\claims'
where CycleId = 'GDI_RALGClaimGen' 
	  and CycleStateSeq=3
	  and CycleState='CLAIMARCH'
      and CycleEndPoint = 'archive\GDI\out\ALG'