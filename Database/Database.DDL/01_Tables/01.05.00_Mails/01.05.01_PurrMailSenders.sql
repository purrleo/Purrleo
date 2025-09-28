use Purrleo;
-- PurrMailSenders.sql - Version 1.0.0
-- PROMPT Create Table PurrMailSenders
create table PurrMailSenders
(
	MseId			int				not null primary key auto_increment		comment 'Primary Key',
	MseLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	MseEDate		datetime		not null								comment 'Valid To',
	MseKey			varchar(10)		not null								comment 'Unique Sender Key',
	MseDesc			varchar(200)	not null								comment 'Description',
    MseSmtpAddress	varchar(200)	not null								comment 'Smtp Server Address',
    MseSmtpPort		int				not null								comment 'Smtp Server Port',
    MseUsername		varchar(200)	not null								comment 'Username for the Smtp Server',
    MsePassword		varchar(200)	not null								comment 'Password for the Smtp Server'
)
comment = 'Table of mail senders';

-- Unique Constraints
-- PROMPT Create Constraint PurrMseKeyUK
alter table PurrMailSenders add
(
	constraint PurrMseKeyUK
	unique (MseKey)
);

-- PROMPT Create Constraint PurrMseUsernameUK
alter table PurrMailSenders add
(
	constraint PurrMseUsernameUK
	unique (MseUsername)
);