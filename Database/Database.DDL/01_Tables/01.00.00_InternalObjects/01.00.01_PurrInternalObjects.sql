use Purrleo;

-- PurrInternalObjects.sql - Version 1.0.0
-- PROMPT Create Table PurrInternalObjects
create table PurrInternalObjects
(
	ItoId			int				not null primary key auto_increment		comment 'Primary Key',
	ItoLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	ItoSDesc		varchar(10)		not null								comment 'Short',
	ItoDesc			varchar(200)	not null								comment 'Description',
	ItoExternalId	varchar(8)		not null								comment 'External Id for order of installation',
	ItoType			varchar(20)	not null									comment 'Object Type'
)
comment = 'Table of Internal database objects';

-- Check Constraints
-- PROMPT Create Constraint PurrItoSDescCK
alter table PurrInternalObjects add
(
	constraint PurrItoSDescCK
	check (substr(ItoSDesc, 1, 4) = 'PURR')
);

-- PROMPT Create Constraint PurrItoTypeCK
alter table PurrInternalObjects add
(
	constraint PurrItoTypeCK
	check (ItoType in ('TABLE','PROCEDURE','FUNCTION','TRIGGER'))
);

-- PROMPT Create Constraint PurrItoExternalIdCK
alter table PurrInternalObjects add
(
	constraint PurrItoExternalIdCK
	check (ItoExternalId regexp '^[0-9]{2}\\.[0-9]{2}\\.[0-9]{2}$')
);

-- Unique Constraints
-- PROMPT Create Constraint PurrItoSDescUK
alter table PurrInternalObjects add
(
	constraint PurrItoSDescUK
	unique (ItoSDesc)
);

-- PROMPT Create Constraint PurrItoDescUK
alter table PurrInternalObjects add
(
	constraint PurrItoDescUK
	unique (ItoDesc)
);

-- Indexes
-- PROMPT Create Constraint PurrItoSDescI
create index PurrItoSDescI on PurrInternalObjects(ItoSDesc);
