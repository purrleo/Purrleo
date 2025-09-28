use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.26_RequestResetProfilePassword.sql							--
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Setup the reset of a given profiles (ProEmail )password by		--
-- creating a profile reset action.									--
-- -------------------------------------------------------------------
create procedure RequestResetProfilePassword(in pInput longtext, out pOutput longtext)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002426';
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
		declare vEmail		varchar(200);
		declare vActionKey	varchar(32);
		declare vProId		int;

		set vErrorLevel := 100001;
		-- Read Json!
		set vEmail		:= json_unquote(json_extract(pInput, '$.USE'));

		set vErrorLevel := 200001;
		-- Select Profile!
		select	ProId
		into	vProId
		from	PurrProfiles
		where	ProEmail = vEmail;

		set vErrorLevel := 200002;
		-- Profile exists?
		if vProId is null then
			set pOutput := json_set('{}', '$.STATE', 'ERROR');
			leave main_block;
		end if;

		set vErrorLevel := 300001;
		-- Create Reset Action!
		call CreateProfileAction(vProId,'RESET_ACTION',null,null,null,'Y',vActionKey);

		set vErrorLevel := 400000;
		-- Set Result!
        set pOutput := '{}';
        set pOutput := json_set(pOutput, '$.STATE', 'OK');
        set pOutput	:= json_set(pOutput, '$.PROID', vProId);
		set pOutput	:= json_set(pOutput, '$.ACTIONKEY', vActionKey);
	end;

	set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;