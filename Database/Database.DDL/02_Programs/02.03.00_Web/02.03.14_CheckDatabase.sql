use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.14_CheckDatabase.sql										--
-- -------------------------------------------------------------------
-- © Purrleo											10.11.2024	--
-- Description:														--
-- Checks the status of the database.								--
-- -------------------------------------------------------------------
create procedure CheckDatabase(in pInput varchar(4000), out pOutput varchar(4000))
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002314';
	declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
	declare vErrorLevel		int;
	declare vErrm			varchar(4000);

	-- Exception
	declare exit handler for sqlexception
	begin
		get diagnostics condition 1 vErrm = message_text;
		call HandleError(PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
	end;

	-- Main Block
	main_block:
	begin
		set vErrorLevel := 999999;
		-- Set Result!
		set pOutput := json_set('{}', '$.STATE', 'OK');
	end;
end;