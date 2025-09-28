use Purrleo;

-- PurrDetInsT.sql - Version 1.0.0
-- PROMPT Create Trigger PurrDetInsT
create trigger PurrDetInsT after insert on PurrDetails
for each row
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR003001';
	declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
	declare vErrorLevel		int;
	declare vErrm			varchar(4000);
	declare vMax			int;
	declare vCnt			int;
	
	-- Exception
	declare exit handler for sqlexception
	begin
		get diagnostics condition 1 vErrm = message_text;
		call HandleError(PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
	end;

	-- Select maximum and actual of details amount per scope/type/pk.
	select	DtpMaxAmount, count(*)
	into	vMax, vCnt
	from	PurrDetailTypes
	join	PurrDetails	Details		on (Details.DetDtpId = DtpId and Details.DetDscId = NEW.DetDscId and Details.DetPK = NEW.DetPK)
	group	by DtpMaxAmount;

	-- Raise Exception if actual exceeds maximum amount.
	if vMax < vCnt and vMax is not null then
		call ThrowError('Maximum amount of details reached!');
	end if;
end;