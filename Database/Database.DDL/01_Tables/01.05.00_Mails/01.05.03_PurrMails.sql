use Purrleo;
-- PurrMails.sql - Version 1.0.0
-- PROMPT Create Table PurrMails
create table PurrMails
(
	MaiId			int				not null primary key auto_increment		comment 'Primary Key',
	MaiLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	MaiEDate		datetime		not null								comment 'Valid To',
	MaiMtyId		int				not null								comment 'Join to PurrMailTypes(MtyId)',
	MaiLanId		int				not null								comment 'Join to PurrLanguages(LanId)',
	MaiSubject		varchar(200)	not null								comment 'Mail Subject',
	MaiBody			text			not null								comment 'Mail Body'
)
comment = 'Table of mail definitions in a given language with placeholders';

-- Foreign Keys
-- PROMPT Create Constraint PurrMaiMtyIdFK
alter table PurrMails add
(
	constraint PurrMaiMtyIdFK
	foreign key (MaiMtyId)
	references PurrMailTypes(MtyId)
);

-- PROMPT Create Constraint PurrMaiLanIdFK
alter table PurrMails add
(
	constraint PurrMaiLanIdFK
	foreign key (MaiLanId)
	references PurrLanguages(LanId)
);

-- Unique Constraints
-- PROMPT Create Constraint PurrMaiUK
alter table PurrMails add
(
	constraint PurrMaiUK
	unique (MaiMtyId, MaiLanId)
);