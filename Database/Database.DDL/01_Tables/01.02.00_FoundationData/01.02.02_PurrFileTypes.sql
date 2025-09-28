use Purrleo;

-- PurrFileTypes.sql - Version 1.0.0
-- PROMPT Create Table PurrFileTypes
create table PurrFileTypes
(
	FtyId			int				not null primary key auto_increment		comment 'Primary Key',
	FtyLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	FtyKey			varchar(20)		not null								comment 'Unique key',
	FtyExtension	varchar(10)		not null								comment 'Extension (e.g. ".png")',
	FtyDesc			varchar(200)											comment 'Description'
)
comment = 'Table of File types';

-- Unique Constraints
-- PROMPT Create Constraint PurrFtyKeyUK
alter table PurrFileTypes add
(
	constraint PurrFtyKeyUK
	unique (FtyKey)
);