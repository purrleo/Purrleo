use Purrleo;

-- PurrLogs.sql - Version 1.0.0
-- PROMPT Create Table PurrLogs
create table PurrLogs
(
	LogId			int				not null primary key auto_increment		comment 'Primary Key',
	LogLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	LogLtyId		int				not null								comment 'Join to PurrLogTypes(LtyId)',
	LogDate			timestamp		not null								comment 'Log Date',
	LogText			text			not null								comment 'Log Content'
)
comment = 'Table of logs used for storage by remote applications and database internal programs';

-- Foreign Keys
-- PROMPT Create Constraint PurrLogLtyIdFK
alter table PurrLogs add
(
	constraint PurrLogLtyIdFK
	foreign key (LogLtyId)
	references PurrLogTypes (LtyId)
);