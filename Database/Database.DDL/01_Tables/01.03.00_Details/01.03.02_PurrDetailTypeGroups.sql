use Purrleo;

-- PurrDetailTypeGroups.sql - Version 1.0.0
-- PROMPT Create Table PurrDetailTypeGroups
create table PurrDetailTypeGroups
(
	DtgId		int				not null primary key auto_increment		comment 'Primary Key',
	DtgLmDate	datetime		not null default current_timestamp()	comment 'Last Modified',
	DtgEDate	datetime		not null								comment 'Valid To',
	DtgSDesc	varchar(20)		not null								comment 'Short',
	DtgDesc		varchar(200)	not null								comment 'Description'
)
comment = 'Table of detail type groups';

-- Unique Constraints
-- PROMPT Create Constraint PurrDtgSDescUK
alter table PurrDetailTypeGroups add
(
	constraint PurrDtgSDescUK
	unique (DtgSDesc)
);