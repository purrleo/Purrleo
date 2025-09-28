use Purrleo;

-- PurrDetails.sql - Version 1.0.0
-- PROMPT Create Table PurrDetails
create table PurrDetails
(
	DetId			int				not null primary key auto_increment		comment 'Primary Key',
	DetLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	DetBDate		datetime		not null								comment 'Valid From',
	DetEDate		datetime		not null								comment 'Valid To',
	DetDscId		int				not null								comment 'Join to PurrDetailScopes(DscId)',
	DetDtpId		int				not null								comment 'Join to PurrDetailTypes(DtpId)',
	DetFtyId		int														comment 'Detail filetype, Join to PurrFileTypes(FtyId)',
	DetNo			int				not null								comment 'Detail sorting number',
	DetPK			int				not null								comment 'Join the DetailScopes table DscTabName(DscPKColName)',
	DetValueC		varchar(300)											comment 'Varchar value',
	DetValueN		decimal													comment 'Numeric value',
	DetValueD		datetime												comment 'Datetime value',
	DetValueT		text													comment 'Text (char lob) value',
	DetValueB		longblob												comment 'Binary large object value',
	DetValueLvvId	int														comment 'LovValue, Join to PurrLovValues(LvvId)'
)
comment = 'Table of details';

-- Foreign Keys
-- PROMPT Create Constraint PurrDetDscIdFK
alter table PurrDetails add
(
	constraint PurrDetDscIdFK
	foreign key (DetDscId)
	references PurrDetailScopes (DscId)
);

-- PROMPT Create Constraint PurrDetDtpIdFK
alter table PurrDetails add
(
	constraint PurrDetDtpIdFK
	foreign key (DetDtpId)
	references PurrDetailTypes (DtpId)
);

-- PROMPT Create Constraint PurrDetFtyIdFK
alter table PurrDetails add
(
	constraint PurrDetFtyIdFK
	foreign key (DetFtyId)
	references PurrFileTypes (FtyId)
);

-- Unique Constraints
-- PROMPT Create Constraint PurrDetNoUK
alter table PurrDetails add
(
	constraint PurrDetNoUK
	unique (DetDscId, DetDtpId, DetPK, DetNo)
);

-- Check Constraints
-- PROMPT Create Constraint PurrDetFtyCK
alter table PurrDetails add
(
	constraint PurrDetFtyCK
	check ((DetValueB is null and DetFtyId is null) or (DetValueB is not null and DetFtyId is not null))
);

-- PROMPT Create Constraints PurrDetNoCK
alter table PurrDetails add
(
	constraint PurrDetNoCK
	check (DetNo >= 0)
);

-- PROMPT Create Index PurrDetPKI
create index PurrDetPKI on PurrDetails(DetId, DetPK);