use Purrleo;

-- PurrDetailScopes.sql - Version 1.0.0
-- PROMPT Create Table PurrDetailScopes
create table PurrDetailScopes
(
	DscId			int				not null primary key auto_increment		comment 'Primary Key',
	DscLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	DscEDate		datetime		not null								comment 'Valid To',
	DscItoId		int				not null								comment 'Table internal object entry, Join to PurrInternalObjects(ItoId)',
	DscDesc			varchar(200)	not null								comment 'Description',
	DscTabName		varchar(64)		not null								comment 'Table name',
	DscPKColName	varchar(64)		not null								comment 'Table Primary Key column'
)
comment = 'Table of detailscopes';

-- Foreign Keys
-- PROMPT Create Constraint PurrDscItoIdFK
alter table PurrDetailScopes add
(
	constraint PurrDscItoIdFK
	foreign key (DscItoId)
	references PurrInternalObjects(ItoId)
);

-- Check Constraints
-- PROMPT Create Constraint PurrDscTabNameCK
alter table PurrDetailScopes add
(
	constraint PurrDscTabNameCK
	check (DscTabName = upper(DscTabName))
);

-- Unqiue Constraints
-- PROMPT Create Constraint PurrDscTabNameUK
alter table PurrDetailScopes add
(
	constraint PurrDscTabNameUK
	unique (DscTabName)
);

-- PROMPT Create Constraint PurrDscPKColName
alter table PurrDetailScopes add
(
	constraint PurrDscPKColNameUK
	unique (DscPKColName)
);

-- Indexes
-- PROMPT Create Index PurrDscTabNameI
create index PurrDscTabName on PurrDetailScopes(DscTabName);