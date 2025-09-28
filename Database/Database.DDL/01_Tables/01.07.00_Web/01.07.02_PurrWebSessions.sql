use Purrleo;

-- PurrWebSessions.sql - Version 1.0.0
-- PROMPT Create Table PurrWebSessions
create table PurrWebSessions
(
	WesId			int				not null primary key auto_increment		comment 'Primary Key',
	WesLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	WesGuid			varchar(32)		not null								comment 'Session Guid',
	WesWstId		int				not null								comment 'Web session type, join to PurrWebSessionTypes(WstId)',
	WesIPAddress	varchar(15)												comment 'IP Address of the session',
	WesBDate		datetime		not null								comment 'Valid From',
	WesEDate		datetime		not null								comment 'Valid To',
	WesProId		int				not null								comment 'Profile, join to PurrProfiles(ProId)'
)
comment = 'Table of web sessions';

-- Unique Constraints
-- PROMPT Create Constraint PurrWesGuidUK
alter table PurrWebSessions add
(
	constraint PurrWesGuidUK
	unique (WesGuid)
);