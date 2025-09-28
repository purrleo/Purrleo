use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.02_CheckWebSessionInternal.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											17.10.2024	--
-- Description:														--
-- Check the status of a websession and extend if possible.			--
-- -------------------------------------------------------------------
create procedure CheckWebSessionInternal (
	in	pActionDate				datetime,
	in	pGuid					varchar(32),
	out	pProId					int,
	out	pState					varchar(20),
	out pWesEDate				datetime,
	out pWstCountdownSeconds	int
)
begin
	-- Constants
	declare PROGRAM_NAME    varchar(10)		default 'PURR002302';
	declare FILE_VERSION    varchar(100)	default '1.0.0';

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
	check_block:
	begin
		-- Variables
		declare vWesId					int;
		declare vWesBDate				datetime;
		declare vWesEDate				datetime;
		declare vWesProId				int;
		declare vWstExtendSeconds		int;
		declare vWstCountdownSeconds	int;
		declare vWstMaxSeconds			int;

		set vErrorLevel := 101000;
		-- Select WebSession!
		select	WesId, WesBDate, WesEDate, WesProId, WstExtendSeconds, WstCountdownSeconds, WstMaxSeconds
		into	vWesId, vWesBDate, vWesEDate, vWesProId, vWstExtendSeconds, vWstCountdownSeconds, vWstMaxSeconds
		from	PurrWebSessions
		join	PurrWebSessionTypes on (WstId = WesWstId)
		where	WesGuid = pGuid;

		set vErrorLevel := 102000;
		-- Check existance!
		if vWesId is null then
			set pState := 'INVALID';
			leave check_block;
		end if;

		set vErrorLevel := 103000;
		-- Check validity!
		if vWesEDate < pActionDate then
			set pState := 'TIMEOUT';
			leave check_block;
		end if;

		set vErrorLevel := 104000;
		-- Extend Session End-Date!
		set vWesEDate := least(
			date_add(vWesBDate, interval vWstMaxSeconds second),
			date_add(pActionDate, interval vWstExtendSeconds second)
		);

		set vErrorLevel := 105000;
		-- Update Session!
		update	PurrWebSessions
		set		WesLmDate = current_timestamp(),
				WesEDate = vWesEDate
		where	WesId = vWesId;

		set vErrorLevel := 106000;
		-- Set Output!
		set pProId					:= vWesProId;
		set pState					:= 'OK';
		set pWesEDate				:= vWesEDate;
		set pWstCountdownSeconds	:= vWstCountdownSeconds;
	end;
end;