 

IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_CarrierId') 
drop index [IDX_CarrierId] ON [dbo].[ClaimsData]; 
 



 

IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_CrossoverDateStatus') 
drop index [IDX_CrossoverDateStatus] ON [dbo].[ClaimsData]; 
 



IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_CrossoverDateCarrierIdStatus') 
drop index [IDX_CrossoverDateCarrierIdStatus] ON [dbo].[ClaimsData]; 
 




IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_PayorIdStatus') 
drop index [IDX_PayorIdStatus] ON [dbo].[ClaimsData]; 
 


IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_EINStatus') 
drop index [IDX_EINStatus] ON [dbo].[ClaimsData];
 


IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_CrossoverDateStatus') 
drop index [IDX_CrossoverDateStatus] ON [dbo].[TransactionsData];
 

IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_ClaimNumber') 
drop index [IDX_ClaimNumber] ON [dbo].[ClaimsData];


IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_ServiceFromStatus') 
drop index [IDX_ServiceFromStatus] ON [dbo].[ClaimsData];


IF  EXISTS (SELECT * FROM sys.indexes WHERE NAME = N'IDX_PatientLastNameStatus') 
drop index [IDX_PatientLastNameStatus] ON [dbo].[ClaimsData];