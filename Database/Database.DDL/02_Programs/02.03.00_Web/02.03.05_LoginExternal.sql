use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.04_LoginExternal.sql										--
-- -------------------------------------------------------------------
-- © Purrleo											 08.11.2024	--
-- Description:														--
-- Public login procedure returning state.						    --
-- -------------------------------------------------------------------
create procedure LoginPublic (in pInput longtext, out pOutput longtext)
begin
    -- Constants
    declare PROGRAM_NAME    varchar(10)     default 'PURR002304';
    declare FILE_VERSION    varchar(100)    default '1.0.0';

    -- Variables
    declare vErrorLevel     int;
    declare vErrm           varchar(4000);

	-- Exception
	declare exit handler for sqlexception
	begin
		get diagnostics condition 1 vErrm = message_text;
		call HandleError(PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
	end;

	-- Main Block
	main_block:
	begin
        declare vProId      int;
        declare vLoginState varchar(20);

        set vErrorLevel := 100000;
        -- Call internal procedure!
        call LoginInternal(pInput,vProId,vLoginState);

        set vErrorLevel := 200000;
        -- Set Result!
        set pOutput := json_set('{}','$.STATE',vLoginState);
    end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;