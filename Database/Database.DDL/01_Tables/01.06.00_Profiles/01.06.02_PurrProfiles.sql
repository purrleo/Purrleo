use Purrleo;

-- PurrProfiles.sql - Version 1.0.0
-- PROMPT Create Table PurrProfiles
create table PurrProfiles
(
	ProId 			int 			not null primary key auto_increment						comment 'Primary Key',
	ProLmDate		datetime		not null default current_timestamp()					comment 'Last Modified',
	ProPtyId		int				not null												comment 'Profile type, join to PurrProfileTypes(PtyId)',
	ProBDate		datetime		not null default '1900-01-01'							comment 'Valid From',
	ProEDate		datetime		not null default '1900-01-01'							comment 'Valid To',
	ProEmail 		varchar(200) 	not null												comment 'Email address',
	ProPassword		varchar(200)	not null												comment 'Password',
	ProName1		varchar(100)	not null												comment 'Last Name / Company Name',
	ProName2		varchar(100)															comment 'First Name',
	ProName3		varchar(100)															comment 'Middle Name',
	ProBorn			datetime		not null												comment 'Born',
	ProLanId		int				not null												comment 'Preferred Language, Join to PurrLanguages(LanId)',
	ProDeleted		datetime				 default null									comment 'When was the profile deleted, null if not deleted',
	ProActive		varchar(1)		not null default 'N'									comment 'Active Flag (Y/N)'
)
comment = 'Table of profiles';

-- Foreign Key Constraints
-- PROMPT Create Constraint PurrProLanIdFK
alter table PurrProfiles add
(
	constraint PurrProLanIdFK
	foreign key (ProLanId)
	references PurrLanguages(LanId)
);

-- Check Constraints
-- PROMPT Create Constraint PurrProEDateCK
alter table PurrProfiles add
(
	constraint PurrProEDateCK
	check (ProEDate >= ProBDate)
);

-- PROMPT Create Constraint PurrProActiveCK
alter table PurrProfiles add
(
	constraint PurrProActiveCK
	check (ProActive in ('Y', 'N'))
);

-- Unique Constraints
-- PROMPT Create Constraint PurrProEmailUK
alter table PurrProfiles add
(
	constraint PurrProEmailUK
	unique (ProEmail)
);

-- Indexes
-- PROMPT Create Index PurrProEmailIdx
alter table PurrProfiles add
(
	index PurrProEmailIdx (ProEmail)
);