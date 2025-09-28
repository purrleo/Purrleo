use Purrleo;

-- PurrLanguages.sql - Version 1.0.0
-- PROMPT Create Table PurrLanguages
create table PurrLanguages
(
	LanId		int				not null primary key auto_increment		comment 'Primary Key',
	LanLmDate	datetime		not null default current_timestamp()	comment 'Last Modified',
	LanCode		varchar(3)		not null								comment '3 letter ISO Code',
	LanSDesc	varchar(20)		not null								comment 'Short',
	LanDesc		varchar(200)											comment 'Description'
)
comment = 'Table of languages';

-- Unique Constraints
-- PROMPT Create Constraint PurrLanCodeUK
alter table PurrLanguages add
(
	constraint PurrLanCodeUK
	unique (LanCode)
);

-- PROMPT Create Constraint PurrLanSDescUK
alter table PurrLanguages add
(
	constraint PurrLanSDescUK
	unique (LanSDesc)
);