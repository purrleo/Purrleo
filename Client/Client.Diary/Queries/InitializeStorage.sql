PRAGMA foreign_keys = ON;

-- PROMPT Create Table PurrActivityTypes
create table PurrActivityTypes (
	AtyId integer primary key autoincrement,
	AtyLmDate text not null,
	AtyNo integer not null,
	AtySDesc text not null,
	AtyDesc text not null
);

-- PROMPT Insert PurrActivityTypes
insert into PurrActivityTypes (AtyLmDate, AtyNo, AtySDesc, AtyDesc)
	select $sysdate,0,'WORK','Work' union
	select $sysdate,1,'STUDY','Study' union
	select $sysdate,2,'EXERCISE','Exercise' union
	select $sysdate,3,'CHORE','Chore' union
	select $sysdate,4,'SLEEP','Sleep' union
	select $sysdate,5,'FREE','Free';

-- PROMPT Create Table PurrTaskTypes
create table PurrTaskTypes (
	TtyId integer primary key autoincrement,
	TtyLmDate text not null,
	TtyNo integer not null,
	TtySDesc text not null,
	TtyDesc text not null
);

-- PROMPT Insert PurrTaskTypes
insert into PurrTaskTypes (TtyLmDate, TtyNo, TtySDesc, TtyDesc)
	select $sysdate,0,'WORK','Work' union
	select $sysdate,1,'STUDY','Study' union	
	select $sysdate,2,'APPOINTMENT','Appointment' union
	select $sysdate,3,'MISC','Miscellaneous';

-- PROMPT Create Table PurrTaskPriorities
create table PurrTaskPriorities (
	TprId integer primary key autoincrement,
	TprLmDate text not null,
	TprNo text not null,
	TprDesc text not null
);

-- PROMPT Insert PurrTaskPriorities
insert into PurrTaskPriorities (TprLmDate, TprNo, TprDesc)
	select $sysdate,4,'Very High' union
	select $sysdate,3,'High' union
	select $sysdate,2,'Medium' union
	select $sysdate,1,'Low' union
	select $sysdate,0,'Very Low';


-- PROMPT Create Table PurrImageFormats
create table PurrImageFormats (
	ImfId integer primary key autoincrement,
	ImfLmDate text not null,
	ImfNo integer not null,
	ImfSDesc text not null,
	ImfDesc text not null
);

-- PROMPT Insert PurrImageFormats
insert into PurrImageFormats (ImfLmDate, ImfNo, ImfSDesc, ImfDesc)
	select $sysdate,0,'.png','Portable Network Graphic' union
	select $sysdate,1,'.jpeg','Joint Photographic Experts Group' union
	select $sysdate,2,'.jpg','Joint Photographic Experts Group';


-- PROMPT Create Table PurrGoalTypes
create table PurrGoalTypes (
	GtyId integer primary key autoincrement,
	GtyLmDate text not null,
	GtyNo integer not null,
	GtySDesc text not null,
	GtyDesc text not null
);

-- PROMPT Insert PurrGoalTypes
insert into PurrGoalTypes (GtyLmDate,GtyNo,GtySDesc,GtyDesc)
	select $sysdate,0,'WORK','Work' union
	select $sysdate,1,'STUDY','Study' union
	select $sysdate,2,'FINANCE','Finance' union
	select $sysdate,3,'EXERCISE','Exercise' union
	select $sysdate,4,'FREE','Free' union
	select $sysdate,5,'OTHER','Other';

--------------------------------------------------------------
-- Entries													--
--------------------------------------------------------------

-- PROMPT Create Table PurrDayEntries
create table PurrDayEntries (
	DyeId integer primary key autoincrement,
	DyeLmDate text not null,
	DyeDate text not null,
	-- Unique Constraints
	unique (DyeDate)
);

-- PROMPT Create Table PurrDayTemplates
create table PurrDayTemplates (
	DtpId integer primary key autoincrement,
	DtpLmDate text not null,
	DtpDesc text
);

-- PROPMT Create Table PurrWeekdays
create table PurrWeekdays (
	WdyId integer primary key autoincrement,
	WdyLmDate text not null,
	WdyNo integer not null,
	WdyDesc text not null,
	-- Foreign Keys
	WdyDtpId integer,
	-- Foreign Key Constraints
	foreign key (WdyDtpId) references PurrDayTemplates (DtpId)
);

-- PROMPT Insert PurrWeekdays
insert into PurrWeekdays (WdyLmDate, WdyNo, WdyDesc)
	select $sysdate,1,'Monday' union
	select $sysdate,2,'Tuesday' union
	select $sysdate,3,'Wednesday' union
	select $sysdate,4,'Thursday' union
	select $sysdate,5,'Friday' union
	select $sysdate,6,'Saturday' union
	select $sysdate,7,'Sunday';

-- PROMPT Create Table PurrActivities 
create table PurrActivities (
	ActId integer primary key autoincrement,
	ActLmDate text not null,
	ActSDesc text,
	ActDesc text,
	ActBegin integer not null,
	ActEnd integer not null,
	-- Foreign Keys
	ActAtyId integer,
	ActDyeId integer,
	ActDtpId integer,
	-- Foreign Key Constraints
	foreign key (ActAtyId) references PurrActivityTypes (AtyId),
	foreign key (ActDyeId) references PurrDayEntries (DyeId),
	foreign key (ActDtpId) references PurrDayTemplates (DtpId),
	-- Check Constraints
	check (
		(ActDyeId is not null and ActDtpId is null) or
		(ActDyeId is null and ActDtpId is not null)
	),
	check (ActBegin between 0 and 86400),
	check (ActEnd between 0 and 86400),
	check (ActBegin <= ActEnd)
);

-- PROMPT Create Table PurrTasks
create table PurrTasks (
	TasId integer primary key autoincrement,
	TasLmDate text not null,
	TasDesc text,
	TasDone text not null default 'N',
	-- Foreign Keys
	TasTtyId integer not null,
	TasTprId integer not null,
	TasDyeId integer,
	TasDtpId integer,
	-- Foreign Key Constraints
	foreign key (TasTtyId) references PurrTaskTypes (TtyId),
	foreign key (TasTprId) references PurrTaskPriorities (TprId),
	foreign key (TasDyeId) references PurrDayEntries (DyeId),
	foreign key (TasDtpId) references PurrDayTemplates (DtpId),
	-- Check Constraints
	check (TasDone in ('Y','N')),
	check (
		(TasDyeId is not null and TasDtpId is null) or
		(TasDyeId is null and TasDtpId is not null)
	)
);

-- PROMPT Create Table PurrTexts
create table PurrTexts (
	TexId integer primary key autoincrement,
	TexLmDate text not null,
	TexDesc text not null,
	TexContent text,
	-- Foreign Keys
	TexDyeId integer not null,
	-- Foreign Key Constraints
	foreign key (TexDyeId) references PurrDayEntries (DyeId)
);

-- PROMPT Create Table PurrImages
create table PurrImages (
	ImgId integer primary key autoincrement,
	ImgLmDate text not null,
	ImgNo integer not null,
	ImgData blob not null,
	-- Foreign Keys
	ImgImfId integer not null,
	ImgDyeId integer not null,
	-- Foreign Key Constraints
	foreign key (ImgImfId) references PurrImageFormats (ImfId),
	foreign key (ImgDyeId) references PurrDayEntries (DyeId),
	-- Unique Constraints
	unique (ImgDyeId, ImgNo)
);

--------------------------------------------------------------
-- Goals													--
--------------------------------------------------------------

-- PROMPT Create Table PurrGoals
create table PurrGoals (
	GoaId integer primary key autoincrement,
	GoaLmDate text not null,
	GoaDesc text,
	GoaAmount integer,
	GoaQuantity real,
	GoaBDate text not null,
	GoaEDate text not null,
	-- Foreign Keys
	GoaGtyId integer not null,
	-- Foreign Key Constraints
	foreign key (GoaGtyId) references PurrGoalTypes (GtyId),
	-- Check Constraints
	check ((GoaAmount > 0 and GoaQuantity is null) or (GoaAmount is null and GoaQuantity > 0))
);

-- PROMPT Create PurrGoalSteps
create table PurrGoalSteps (
	GosId integer primary key autoincrement,
	GosLmDate text not null,
	GosQuantity real default 1,
	GosDate text not null,
	-- Foreign Keys
	GosGoaId integer not null,
	-- Foreign Key Constraints
	foreign key (GosGoaId) references PurrGoals (GoaId),
	-- Check Constraints
	check (GosQuantity >= 0),
	-- Unique Constraints
	unique (GosGoaId, GosDate)
);