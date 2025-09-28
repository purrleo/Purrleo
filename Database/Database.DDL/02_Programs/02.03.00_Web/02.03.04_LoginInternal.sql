use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.03_LoginInternal.sql										--
-- -------------------------------------------------------------------
-- © Purrleo											 02.11.2024	--
-- Description:														--
-- Login using a json input.										--
-- -------------------------------------------------------------------
create procedure LoginInternal (
	in 	pData	varchar(4000),
	out	pProId	int,
	out	pState	varchar(20)
)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002303';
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
		declare vLoginType	varchar(20);

		set vErrorLevel := 100100;
		-- Get Login-Type!
		set vLoginType := json_unquote(json_extract(pData, '$.LOGINTYPE'));

		set vErrorLevel := 200000;
		-- Execute Login!
		if vLoginType = 'WEBSESSION' then
			set vErrorLevel := 210000;
			-- WebSession Login!
			web_session_block:
			begin
				-- Parameters
				declare vGuid					varchar(32);
				declare vProId					int;
				declare vWesEDate				datetime;
				declare vWstCountdownSeconds	int;

				set vErrorLevel := 210100;
				-- Read Json!
				set vGuid	:= json_unquote(json_extract(pData, '$.GUID'));

				set vErrorLevel := 210200;
				-- Check WebSession!
				call CheckWebSessionInternal (current_timestamp(),vGuid,vProId,pState,vWesEDate,vWstCountdownSeconds);

				set vErrorLevel := 210300;
				-- Set ProId!
				set pProId := vProId;
			end;
		elseif vLoginType = 'USEPWD' then
			-- Login using Username and Password!
			if ProfileLoginInternal(pUsername, pPassword) then
				set vErrorLevel := 220100;
				-- Select Profile-Id!
				select	ProId
				into	pProId
				from	PurrProfiles
				where	ProEmail = pUsername;

				set vErrorLevel := 220200;
				-- Set Status!
				set pState := 'OK';
			else
				set vErrorLevel := 220300;
				-- Set Status!
				set pState := 'ERROR';
			end if;
		end if;
	end;
end;