use Purrleo;
-- -------------------------------------------------------------------
-- 02.02.01_CreateLog.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											28.07.2024	--
-- Description:														--
-- Log Data to the database.										--
-- -------------------------------------------------------------------
create procedure CreateLog(in pMetaData varchar(4000), in pBody text)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002200';
	declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
	declare vErrorLevel     int;
    declare vErrm           varchar(4000);

	-- Exception
	declare exit handler for sqlexception
	begin
		get diagnostics condition 1 vErrm = message_text;
		call HandleError(PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
	end;

	set vErrorLevel := 100000;
	-- Main Block
	create_block:
	begin
		-- Parameters
		declare vLtyId			int;
		declare vLogNo			int;
		declare vLogUuid		varchar(100);
		declare vLogDate		datetime;

		set vErrorLevel := 100100;
		-- Read MetaData
		set vLtyId			:= GetLtyId(json_unquote(json_extract(pMetaData, '$.LTYSDESC')), 'Y');
		set vLogDate		:= str_to_date(json_unquote(json_extract(pMetaData, '$.LOGDATE')), '%Y-%m-%dT%H:%i:%s.%f');

		set vErrorLevel := 100200;
		-- Insert Log
		insert into PurrLogs (LogLmDate,LogLtyId,LogDate,LogText)
		values (current_timestamp(),vLtyId,vLogDate,pBody);
	end;
end;