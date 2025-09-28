use Purrleo;
-- PurrProfileActions.sql - Version 1.0.0
-- PROMPT Create Table PurrProfileActions
create table PurrProfileActions
(
	PfaId			int				not null primary key auto_increment		comment 'Primary Key',
	PfaLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	PfaPatId		int				not null								comment 'Join to PurrProfileActionTypes(PatId)',
	PfaProId		int				not null								comment 'Join to PurrProfiles(ProId)',
	PfaFtyId		int														comment 'Action file type, Join to PurrFileTypes(FtyId)',
	PfaEDate		datetime												comment 'Action Valid To, null if no time limit',
	PfaActionKey	varchar(100)	not null								comment 'Identifing Action Key',
	PfaValueC		varchar(4000)											comment 'Varchar Value',
	PfaValueN		decimal(10,2)											comment 'Numeric Value',
	PfaValueD		datetime												comment 'Datetime Value',
	PfaValueT		text													comment 'Text (char lob) value',
	PfaValueB		longblob												comment 'Binary large object value',
	PfaValueLvvId	int														comment 'LovValue, Join to PurrLovValues(LvvId)'
)
comment = 'Table of profile actions';

-- Foreign Keys
-- PROMPT Create Constraint PurrPfaPatIdFK
alter table PurrProfileActions add
(
	constraint PurrPfaPatIdFK
	foreign key (PfaPatId)
	references PurrProfileActionTypes(PatId)
);

-- PROMPT Create Constraint PurrPfaProIdFK
alter table PurrProfileActions add
(
	constraint PurrPfaProIdFK
	foreign key (PfaProId)
	references PurrProfiles(ProId)
);

-- PROMPT Create Constraint PurrPfaFtyIdFK
alter table PurrProfileActions add
(
	constraint PurrPfaFtyIdFK
	foreign key (PfaFtyId)
	references PurrFileTypes(FtyId)
);

-- Check Constraints
-- PROMPT Create Constraint PurrPfaFtyCK
alter table PurrProfileActions add
(
	constraint PurrPfaFtyCK
	check ((PfaValueB is null and PfaFtyId is null) or (PfaValueB is not null and PfaFtyId is not null))
);