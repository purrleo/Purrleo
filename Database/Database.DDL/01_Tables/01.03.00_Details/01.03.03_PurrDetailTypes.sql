use Purrleo;

-- PurrDetailTypes.sql - Version 1.0.0
-- PROMPT Create Table PurrDetailTypes
create table PurrDetailTypes
(
	DtpId				int				not null primary key auto_increment		comment 'Primary Key',
	DtpLmDate			datetime		not null default current_timestamp()	comment 'Last Modified',
	DtpEDate			datetime		not null								comment 'Valid To',
	DtpDtgId			int				not null								comment 'Join to PurrDetailTypeGroups(DtgId)',
	DtpSDesc			varchar(20)		not null								comment 'Short',
	DtpDesc				varchar(200)	not null								comment 'Description',
	DtpMaxAmount		int														comment 'The maximum amount of details with this type per scope''s table entry, null if not limit',
	DtpAllowedDscIds	varchar(1000)	not null								comment 'In-List of allowed PurrDetailScopes-DscIds',
	DtpAllowedFtyIds	varchar(1000)	not null								comment 'In-List of allowed PurrFileTypes-FtyIds',
	DtpDataType			varchar(1)		not null								comment 'Datatype flag: Var(C)har, (N)umeric, (D)atetime, (T)ext, (B)lob, (L)ovValue',
	DtpLovId			int														comment 'Eligible LOV, Join to PurrLovs(LovId)'
)
comment = 'Table of detailtypes';

-- Foreign Keys
-- PROMPT Create Constraint PurrDtpDtgIdFK
alter table PurrDetailTypes add
(
	constraint PurrDtpDtgIdFK
	foreign key (DtpDtgId)
	references PurrDetailTypeGroups (DtgId)
);

-- PROMPT Create Constraint PurrDtpLovIdFK
alter table PurrDetailTypes add
(
	constraint PurrDtpLovId
	foreign key (DtpLovId)
	references PurrLovs (LovId)
);

-- Unique Constraints
-- PROMPT Create Constraint PurrDtpSDescUK
alter table PurrDetailTypes add
(
	constraint PurrDtpSDescUK
	unique (DtpSDesc)
);

-- Check Constraints
-- PROMPT Create Constraint PurrDtpDataTypeCK
alter table PurrDetailTypes add
(
	constraint PurrDtpDataTypeCK
	check (DtpDataType in ('C','N','D','T','B','L'))
);

-- PROMPT Create Constraint PurrDtpLovCK
alter table PurrDetailTypes add
(
	constraint PurrDtpLovCK
	check ((DtpDataType = 'L' and DtpLovId is not null) or (DtpDataType != 'L' and DtpLovId is null))
);

-- PROMPT Create Constraint PurrDtpMaxAmountCK
alter table PurrDetailTypes add
(
	constraint PurrDtpMaxAmountCK
	check (DtpMaxAmount is null or DtpMaxAmount > 0)
);

-- Indexes
-- PROMPT Create Index PurrDtpSDescI
create index PurrDtpSDescI on PurrDetailTypes(DtpSDesc);