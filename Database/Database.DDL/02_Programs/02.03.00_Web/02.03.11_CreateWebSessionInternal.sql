use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.11_CreateWebSessionInternal.sql							--
-- -------------------------------------------------------------------
-- © Purrleo											18.10.2024	--
-- Description:														--
-- Creates a new web session.										--
-- -------------------------------------------------------------------
create procedure CreateWebSessionInternal (
	in	pIPAddress				varchar(40),
	in	pProId					int,
	in	pWstKey					varchar(20),
	out pState					varchar(20),
	out	pGuid					varchar(32),
	out	pWesEDate				datetime,
	out pWstCountdownSeconds	int
)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002311';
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
	create_block:
	begin
		-- Variables
		declare vWstId					int;
		declare vWstInitialSeconds		int;
		declare vWstCountdownSeconds	int;
		declare vGuid					varchar(32);
		declare vWesBDate				datetime;
		declare vWesEDate				datetime;

		set vErrorLevel := 101000;
		-- Select WebSessionType!
		select	WstId, WstInitialSeconds, WstCountdownSeconds
		into	vWstId, vWstInitialSeconds, vWstCountdownSeconds
		from	PurrWebSessionTypes
		where	WstKey = pWstKey;

		set vErrorLevel := 102000;
		-- Check WebSessionType!
		if vWstId is null then
			set pState := 'ERROR';
			leave create_block;
		end if;

		set vErrorLevel := 103000;
		-- Calculate Session Valid-To-Date!
		set vWesBDate := current_timestamp();
		set vWesEDate := date_add(vWesBDate, interval vWstInitialSeconds second);

		set vErrorLevel := 104000;
		-- Generate UUID!
		set vGuid := upper(replace(GetUuid(), '-', ''));

		set vErrorLevel := 105000;
		-- Create new Websession!
		insert into PurrWebSessions (WesLmDate,WesGuid,WesWstId,WesIPAddress,WesBDate,WesEDate,WesProId)
		values (current_timestamp(),vGuid,vWstId,pIPAddress,vWesBDate,vWesEDate,pProId);

		set vErrorLevel := 106000;
		-- Set Ouput!
		set pState					:= 'OK';
		set pGuid					:= vGuid;
		set pWesEDate				:= vWesEDate;
		set pWstCountdownSeconds	:= vWstCountdownSeconds;
	end;
end;