use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.13_CheckWebSession.sql										--
-- -------------------------------------------------------------------
-- © Purrleo											26.08.2024	--
-- Description:														--
-- Checks the validity of an existing websession and extends its	--
-- lifetime if possible.											--
-- -------------------------------------------------------------------
create procedure CheckWebSession(in pInput varchar(4000), out pOutput varchar(4000))
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002313';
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
		-- Variables
		declare vGuid					varchar(32);
		declare vProId					int;
		declare vWesId					int;
		declare vWesEDate				datetime;
		declare vWstExtendSeconds		int;
		declare vWstCountdownSeconds	int;
		declare vWstMaxSeconds			int;
		declare vState					varchar(20);

		set vErrorLevel := 101000;
		-- Read Parameters
		set vGuid		:= json_unquote(json_extract(pInput, '$.GUID'));

		set vErrorLevel := 102000;
		-- Call Internal Procedure!
		call CheckWebSessionInternal (current_timestamp(),vGuid,vProId,vState,vWesEDate,vWstCountdownSeconds);

		set vErrorLevel := 103000;
		-- Set Output!
		set pOutput := '{}';
		set pOutput := json_set(pOutput, '$.STATE', vState);
		set pOutput := json_set(pOutput, '$.WESEDATE', date_format(vWesEDate,'%Y-%m-%dT%H:%i:%s'));
		set pOutput := json_set(pOutput, '$.WSTCOUNTDOWNSECONDS', vWstCountdownSeconds);
	end;
end;