use Purrleo;

-- PurrEventStates.sql - Version 1.0.0
-- PROMPT Create Table PurrEventStates
create table PurrEventStates
(
	EstId			int				not null primary key auto_increment		comment 'Primary Key',
	EstLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	EstEDate		datetime		not null								comment 'Valid To',
	EstEtyId		int				not null								comment 'Join to PurrEventTypes(EtyId)',
	EstSDesc		varchar(20)		not null								comment 'Short',
	EstDesc			varchar(200)	not null								comment 'Description',
	EstState		varchar(1)		not null								comment 'Eventstate flag: (D)efault, (N)one, In (P)rogress, (C)omplete, (F)ailed'
)
comment = 'Table of eventstates';

-- Foreign Keys
-- PROMPT Create Constraint PurrEstEtyIdFK
alter table PurrEventStates add
(
	constraint PurrEstEtyIdFK
	foreign key (EstEtyId)
	references PurrEventTypes (EtyId)
);

-- Unique Constraints
-- PROMPT Create Constraint PurrEstUK
alter table PurrEventStates add
(
	constraint PurrEstUK
	unique (EstEtyId, EstState, EstSDesc)
);

-- Check Constraints
-- PROMPT Create Constraint PurrEstStateCK
alter table PurrEventStates add
(
	constraint PurrEstStateCK
	check (EstState in ('D','N','P','C','F'))
);