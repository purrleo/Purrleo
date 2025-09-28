use Purrleo;
-- PurrLovValues.sql - Version 1.0.0
-- PROMPT Create Table PurrLovValues
create table PurrLovValues
(
	LvvId			int				not null primary key auto_increment		comment 'Primary Key',
	LvvLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	LvvEDate		datetime		not null								comment 'Valid To',
	LvvLovId		int				not null								comment 'Join to PurrLovs(LovId)',
	LvvSortNo		int				not null								comment 'Sorting Number',
	LvvUpdateable	varchar(1)		not null								comment 'Updatable',
	LvvDesc			varchar(200)											comment 'Description',
	LvvValueC		varchar(300)											comment 'Varchar value',
	LvvValueN		decimal													comment 'Numeric value',
	LvvValueD		datetime												comment 'Datetime value'
)
comment = 'Table for storing LOV (List of Values) with various types of values';

-- Foreign Keys
-- PROMPT Create constraint PurrLvvLovIdFK
alter table PurrLovValues add
(
	constraint PurrLvvLovIdFK
	foreign key (LvvLovId)
	references PurrLovs (LovId)
);

-- Check Constraints
-- PROMPT Create constraint PurrLvvUpdateableCK
alter table PurrLovValues add
(
	constraint PurrLvvUpdateableCK
	check (LvvUpdateable in ('Y','N'))
);

-- Indexes
-- PROMPT Create index PurrLvvValueCI
create index PurrLvvValueCI on PurrLovValues (LvvValueC);

-- PROMPT Create index PurrLvvValueNI
create index PurrLvvValueNI on PurrLovValues (LvvValueN);

-- PROMPT Create index PurrLvvValueDI
create index PurrLvvValueDI on PurrLovValues (LvvValueD);