use Purrleo;

-- PurrProfileTypes.sql - Version 1.0.0
-- PROMPT Create Table PurrProfileTypes
create table PurrProfileTypes
(
	PtyId		int				not null primary key auto_increment				comment 'Primary Key',
	PtyLmDate	datetime		not null default current_timestamp()			comment 'Last Modified',
	PtyEDate	datetime		not null										comment 'Valid To',
	PtySDesc	varchar(20)		not null										comment 'Short',
	PtyDesc		varchar(200)	not null										comment 'Description',
	PtyType		varchar(1)		not null										comment 'Type flag: (P)rivate, (B)usiness, (O)ther'
)
comment = 'Table of profile types';

-- Unique Constraints
-- PROMPT Create Constraint PurrPtySDescUK
alter table PurrProfileTypes add
(
	constraint PurrPtySDescUK
	unique (PtySDesc)
);

-- Check Constraints
-- PROMPT Create Constraint PurrPtyTypeCK
alter table PurrProfileTypes add
(
	constraint PurrPtyTypeCK
	check (PtyType in ('P','B','O'))
);