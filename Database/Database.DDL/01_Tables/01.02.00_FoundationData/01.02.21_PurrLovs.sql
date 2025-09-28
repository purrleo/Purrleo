use Purrleo;

-- PurrLovs.sql - Version 1.0.0
-- PROMPT Create Table PurrLovs
create table PurrLovs
(
	LovId		int				not null primary key auto_increment		comment 'Primary Key',
	LovLmDate	datetime		not null default current_timestamp()	comment 'Last Modified',
	LovEDate	datetime		not null								comment 'Valid To',
	LovSDesc	varchar(20)		not null								comment 'Short',
	LovDesc		varchar(200)	not null								comment 'Description'
)
comment = 'Table of LOVs (List of Values) defenitions';

-- Unique Constraints
-- PROMPT Create COnstraint PurrLovSDescUK
alter table PurrLovs add
(
	constraint PurrLovSDescUK
	unique (LovSDesc)
);