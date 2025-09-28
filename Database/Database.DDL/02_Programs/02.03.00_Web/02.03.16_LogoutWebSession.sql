use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.15_LogoutWebSession.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											15.06.2025	--
-- Description:														--
-- Logs out an existing web session.								--
-- -------------------------------------------------------------------
create procedure LogoutWebSession(in pInput varchar(4000), out pOutput varchar(4000))
begin

	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002316';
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

	set vErrorLevel := 100000;
	-- Main Block
	logout_block:
	begin

		-- Variables
		declare vGuid		varchar(32);
		declare vState		varchar(20);

		set vErrorLevel := 101000;
		-- Read Json!
		set vGuid := json_unquote(json_extract(pInput, '$.GUID'));

		set vErrorLevel := 102000;
		-- Call internal Procedure!
		call LogoutWebSessionInternal (vGuid,vState);

		set vErrorLevel := 103000;
		-- Write Result!
		set pOutput := '{}';
		set pOutput := json_set(pOutput, '$.STATE', vState);

	end;

	set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;

end;