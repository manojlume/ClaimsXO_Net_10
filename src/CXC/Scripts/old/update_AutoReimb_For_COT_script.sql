SET QUOTED_IDENTIFIER ON
GO
delete from Participant where EIN='756000689' and Channel='P' and StartDate>='20110101';
GO
