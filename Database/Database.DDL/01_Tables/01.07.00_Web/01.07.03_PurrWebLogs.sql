use Purrleo;

-- 01.07.04_PurrWebLogs.sql - Version 1.0.0
-- PROMPT Create Table PurrWebLogs
create table PurrWebLogs
(
	WelId			int				not null primary key auto_increment		comment 'Primary Key',
	WelAction		varchar(1000)	not null								comment 'Web action',
	WelDate			datetime		not null								comment 'WebLog date',
	WelData			longtext		not null								comment 'Request data',
	WelResult		longtext												comment 'Result data'
)
comment = 'Table of PurrWebLogs';