use Purrleo;

-- PurrEventTypes.sql - Version 1.0.0
-- PROMPT Create Table PurrEventTypes
create table PurrEventTypes
(
	EtyId				int				not null primary key auto_increment		comment 'Primary Key',
	EtyLmDate			datetime		not null default current_timestamp()	comment 'Last Modified',
	EtyEDate			datetime		not null								comment 'Valid To',
	EtySDesc			varchar(20)		not null								comment 'Short',
	EtyDesc				varchar(200)	not null								comment 'Description',
	EtyAllowedEscIds	varchar(1000)	not null								comment 'In-List of allowed PurrEventScopes-EscIds'
)
comment = 'Table of eventtypes';

-- Unique Constraints
-- PROMPT Create Constraint PurrEtySDescUK
alter table PurrEventTypes add
(
	constraint PurrEtySDescUK
	unique (EtySDesc)
);

-- Indexes
-- PROMPT Create Index PurrEtySDescI
create index PurrEtySDescI on PurrEventTypes(EtySDesc);