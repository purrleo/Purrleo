use Purrleo;

-- PurrEvents.sql - Version 1.0.0
-- PROMPT Create Table PurrEvents
create table PurrEvents
(
	EveId				int				not null primary key auto_increment		comment 'Primary Key',
	EveLmDate			datetime		not null default current_timestamp()	comment 'Last Modified',
	EveBDate			datetime		not null								comment 'Valid From',
	EveEDate			datetime		not null								comment 'Valid To',
	EveEscId			int				not null								comment 'Join to PurrEventScopes(EscId)',
	EveEtyId			int				not null								comment 'Join to PurrEventTypes(EtyId)',
	EveEstId			int				not null								comment 'Join to PurrEventStates(EstId)',
	EvePK				int				not null								comment 'Join to EventScopes table EscTabName(EscPKColName)',
	EveCreationDate		datetime		not null default current_timestamp()	comment 'Creation date',
	EveDispatchDate		datetime												comment 'Dispatch date',
	EveDispatchNote		varchar(1000)											comment 'Dispatch note',
	EveNote				varchar(1000)											comment 'Note'
)
comment = 'Table of events';

-- Foreign Keys
-- PROMPT Create Constraint PurrEveEscIdFK
alter table PurrEvents add
(
	constraint PurrEveEscIdFK
	foreign key (EveEscId)
	references PurrEventScopes (EscId)
);

-- PROMPT Create Constraint PurrEveEtyIdFK
alter table PurrEvents add
(
	constraint PurrEveEtyIdFK
	foreign key (EveEtyId)
	references PurrEventTypes (EtyId)
);

-- PROMPT Create Constraint PurrEveEstIdFK
alter table PurrEvents add
(
	constraint PurrEveEstIdFK
	foreign key (EveEstId)
	references PurrEventStates (EstId)
);

-- PROMPT Create Index PurrEvePKI
create index PurrEvePKI on PurrEvents(EveId, EvePK);