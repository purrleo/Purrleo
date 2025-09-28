use Purrleo;

-- PurrProfileActionTypes.sql - Version 1.0.0
-- PROMPT Create Table PurrProfileActions
create table PurrProfileActionTypes
(
	PatId				int				not null primary key auto_increment		comment 'Primary Key',
	PatLmDate			datetime		not null default current_timestamp()	comment 'Last Modified',
	PatEDate			datetime		not null								comment 'Valid To',
	PatTime				time													comment 'Time an action can be executed for, if null no time limit',
	PatSDesc			varchar(20)		not null								comment 'Short',
	PatDesc				varchar(200)											comment 'Description',
	PatUnique			varchar(1)		not null default 'Y'					comment 'Can there be only one action with this type for a profile at the same time (Y/N).',
	PatDataType			varchar(1)												comment 'Datatype flag: Var(C)har, (N)umeric, (D)atetime, (T)ext, (B)lob, (L)ovValue',
	PatLovId			int														comment 'Eligible LOV, Join to PurrLovs(LovId)'
)
comment = 'Table of profile action types';

-- Check Constraints
-- PROMPT Create Constraint PurrPatUniqueCK
alter table PurrProfileActionTypes add
(
	constraint PurrPatUniqueCK
	check (PatUnique in ('Y','N'))
);

-- PROMPT Create Constraint PurrPatDataTypeCK
alter table PurrProfileActionTypes add
(
	constraint PurrPatDataTypeCK
	check (PatDataType in ('C','N','D','T','B','L'))
);

-- PROMPT Create Constraint PurrPatLovCK
alter table PurrProfileActionTypes add
(
	constraint PurrPatLovCK
	check (
		(PatDataType is null and PatLovId is null) or
		(PatDataType = 'L' and PatLovId is not null) or
		(PatDataType != 'L' and PatLovId is null)
	)
);

-- Unique Constraints
-- PROMPT Create Constraint PurrPatSDescUK
alter table PurrProfileActionTypes add
(
	constraint PurrPatSDescUK
	unique (PatSDesc)
);