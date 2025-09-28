use Purrleo;
-- PurrMailTypes.sql - Version 1.0.0
-- PROMPT Create Table PurrMailTypes
create table PurrMailTypes
(
	MtyId			int				not null primary key auto_increment		comment 'Primary Keys',
	MtyLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	MtyEDate		datetime		not null								comment 'Valid To',
	MtyKey			varchar(20)		not null								comment 'Unqiue Type Key',
	MtyMseId		int				not null								comment 'Join to PurrMailSenders(MseId)',
	MtyDesc			varchar(200)	not null								comment 'Description',
    MtyReceiver		varchar(200)	not null								comment 'Receiver placeholder',
	MtyHtml			varchar(1)		not null								comment 'Html mail flag (Y/N)'
)
comment = 'Table of mail types';

-- Foreign Keys
-- PROMPT Create Constraint PurrMtyMseIdFK
alter table PurrMailTypes add
(
	constraint PurrMtyMseIdFK
	foreign key (MtyMseId)
	references PurrMailSenders (MseId)
);

-- Unique Constraints
-- PROMPT Create Constraint PurrMtyKeyUK
alter table PurrMailTypes add
(
	constraint PurrMtyKeyUK
	unique (MtyKey)
);

-- Check Constraints
-- PROMPT Create Constraint PurrMtyHtmlCK
alter table PurrMailTypes add
(
	constraint PurrMtyHtmlCK
	check (MtyHtml in ('Y','N'))
);