use Purrleo;

-- PurrWebSessions.sql - Version 1.0.0
-- PROMPT Create Table PurrWebSessionTypes
create table PurrWebSessionTypes
(
	WstId				int				not null primary key auto_increment		comment 'Primary Key',
	WstLmDate			datetime		not null default current_timestamp()	comment 'Last Modified',
	WstEDate			datetime		not null								comment 'Valid To',
	WstKey				varchar(20)		not null								comment 'Key',
	WstInitialSeconds	int				not null								comment 'Seconds a session will be valid for after creation action',
	WstExtendSeconds	int				not null								comment 'Seconds a session will be extended to after every action',
	WstCountdownSeconds	int				not null								comment 'Seconds a countdown will be shown for',
	WstMaxSeconds		int				not null								comment 'Total seconds a session can be active for'
)
comment = 'Table of session types';

-- Unique Constraints
-- PROMPT Create Constraint PurrWstKeyUK
alter table PurrWebSessionTypes add
(
	constraint PurrWstKeyUK
	unique (WstKey)
);