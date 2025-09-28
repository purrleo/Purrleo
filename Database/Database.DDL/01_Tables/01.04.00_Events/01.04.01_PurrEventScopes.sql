use Purrleo;

-- PurrEventScopes.sql - Version 1.0.0
-- PROMPT Create Table PurrEventScopes
create table PurrEventScopes
(
	EscId			int				not null primary key auto_increment		comment 'Primary Key',
	EscLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	EscEDate		datetime		not null								comment 'Valid To',
	EscItoId		int				not null								comment 'Table internal object entry, Join to PurrInternalObjects(ItoId)',
	EscDesc			varchar(200)	not null								comment 'Description',
	EscTabName		varchar(64)		not null								comment 'Table name',
	EscPKColName	varchar(64)		not null								comment 'Table Primary Key column'
)
comment = 'Table of eventscopes';

-- Foreign Keys
-- PROMPT Create Constraint PurrEscItoIdFK
alter table PurrEventScopes add
(
	constraint PurrEscItoIdFK
	foreign key (EscItoId)
	references PurrInternalObjects(ItoId)
);

-- Check Constraints
-- PROMPT Create Constraint PurrEscTabNameCK
alter table PurrEventScopes add
(
	constraint PurrEscTabNameCK
	check (EscTabName = upper(EscTabName))
);

-- Unqiue Constraints
-- PROMPT Create Constraint PurrEscTabNameUK
alter table PurrEventScopes add
(
	constraint PurrEscTabNameUK
	unique (EscTabName)
);

-- PROMPT Create Constraint PurrEscPKColName
alter table PurrEventScopes add
(
	constraint PurrEscPKColNameUK
	unique (EscPKColName)
);

-- Indexes
-- PROMPT Create Index PurrEscTabNameI
create index PurrEscTabName on PurrEventScopes(EscTabName);