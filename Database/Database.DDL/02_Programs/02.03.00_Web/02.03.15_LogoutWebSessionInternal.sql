use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.15_LogoutWebSessionInternal.sql							--
-- -------------------------------------------------------------------
-- © Purrleo											15.06.2025	--
-- Description:														--
-- Logs out an existing web session.								--
-- -------------------------------------------------------------------
create procedure LogoutWebSessionInternal (
	in	pGuid		varchar(32),
	out pState		varchar(20)
)
begin

	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002315';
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
		declare vWesId		int;
		declare vWesEDate	datetime;

		set vErrorLevel := 101000;
		-- Select Web-Session data!
		select	WesId, WesEDate
		into	vWesId, vWesEDate
		from	PurrWebSessions
		where	WesGuid = pGuid;

		set vErrorLevel := 102000;
		-- Check Web-Session data!
		if (vWesId is null) or (vWesEDate < current_timestamp()) then
			set pState := 'ERROR';
			leave logout_block;
		end if;

		set vErrorLevel := 103000;
		-- Set Web-Session!
		update	PurrWebSessions
		set		WesLmDate = current_timestamp(),
				WesEDate = current_timestamp()
		where	WesId = vWesId;

		set vErrorLevel := 104000;
		-- Set Output!
		set pState := 'OK';

	end;

end;