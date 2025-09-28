use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.12_CreateWebSession.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											24.10.2024	--
-- Description:														--
-- Login a profile and create a new web-session.					--
-- -------------------------------------------------------------------
create procedure CreateWebSession(in pInput varchar(4000), out pOutput varchar(4000))
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002312';
    declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
	declare vErrorLevel		int;
	declare vErrm			varchar(4000);

	-- Exception
    declare exit handler for sqlexception
    begin
	    get diagnostics condition 1 vErrm = message_text;
	    call HandleError (PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
    end;

	set vErrorLevel := 100000;
	-- Main Block
	main_block:
	begin
		-- Json Parameters
		declare vProId		int;
        declare vUsername   varchar(200);
		declare vPassword	varchar(200);
		declare vIPAddress	varchar(40);

		set vErrorLevel := 101000;
		-- Read Json
        set vUsername   := json_unquote(json_extract(pInput, '$.USE'));
		set vPassword   := json_unquote(json_extract(pInput, '$.PWD'));
		set vIPAddress  := json_unquote(json_extract(pInput, '$.IPADDRESS'));

		set vErrorLevel := 102000;
		-- Check Login Data!
		if not ProfileLoginInternal(vUsername, vPassword) then
			set pOutput := json_set('{}', '$.STATE', 'ERROR');
			leave main_block;
		end if;

		set vErrorLevel := 103000;
		-- Create new session!
		session_block:
		begin
            -- Variables
            declare vProId                  int;
            declare vState                  varchar(20);
            declare vGuid                   varchar(32);
            declare vWesEDate               datetime;
            declare vWstCountdownSeconds    int;

			set vErrorLevel := 103100;
			-- Select Profile-Id!
			select  ProId
			into    vProId
			from    PurrProfiles
			where   ProEmail = vUsername;

            set vErrorLevel := 103200;
            -- Call internal Procedure!
            call CreateWebSessionInternal (vIPAddress,vProId,'PROFILE_SESSION',vState,vGuid,vWesEDate,vWstCountdownSeconds);

			set vErrorLevel := 103301;
			-- Initialize Result!
			set pOutput := '{}';

			set vErrorLevel := 103302;
            -- Write Session Data!
            if vState = 'OK' then
                set pOutput := json_set(pOutput, '$.GUID', vGuid);
                set pOutput := json_set(pOutput, '$.WESEDATE', date_format(vWesEDate,'%Y-%m-%dT%H:%i:%s'));
                set pOutput := json_set(pOutput, '$.WSTCOUNTDOWNSECONDS', vWstCountdownSeconds);
            end if;	

			set vErrorLevel := 103303;
			-- Write Result!
			set pOutput := json_set(pOutput, '$.STATE', vState);
		end;
	end;

	set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;