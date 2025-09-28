use Purrleo;

-- PurrErrorLog.sql - Version 1.0.0
-- PROMPT Create Table PurrErrorLog
create table PurrErrorLog
(
	ErlId			int				not null primary key auto_increment		comment 'Primary Key',
	ErlLmDate		datetime		not null default current_timestamp()	comment 'Last Modified',
	ErlItoId		int														comment 'Join to PurrInternalObjects(ItoId)',
	ErlErrorLevel	int														comment 'Error level in the corresponding program',
	ErlMessage		varchar(4000)											comment 'Error message',
	ErlNote			varchar(4000)											comment 'Note'
)
comment = 'Table of error logs from internal database programs';

-- Foreign Keys
-- PROMPT Create Constraint PurrErlItoIdFK
alter table PurrErrorLog add
(
	constraint PurrErlItoIdFK
	foreign key (ErlItoId)
	references PurrInternalObjects (ItoId)
);