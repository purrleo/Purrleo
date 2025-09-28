use Purrleo;

-- PurrLogTypes.sql - Version 1.0.0
-- PROMPT Create Table PurrLogTypes
create table PurrLogTypes
(
	LtyId			int				not null primary key auto_increment		comment 'Primary Key',
	LtyLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	LtySDesc		varchar(20)		not null								comment 'Short',
	LtyDesc			varchar(200)	not null								comment 'Description'
)
comment = 'Table of log types';

-- Unique Constraints
-- PROMPT Create Constraint PurrLtySDescUK
alter table PurrLogTypes add
(
	constraint PurrLtySDescUK
	unique (LtySDesc)
);