use Purrleo;
-- -------------------------------------------------------------------
-- 02.05.20_DeleteProfileStores.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											26.06.2024	--
-- Description:														--
-- Delete a profiles stores by given input data (StyKey/[PstNo]).	--
-- -------------------------------------------------------------------
create procedure DeleteProfileStores(in pInput longtext, out pOutput longtext)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002520';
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
	delete_block:
	begin
		-- Parameters
		declare vProId		int;
		declare vDtgId		int;
		declare vDtpId		int;
		declare vDtpDtgId	int;
		declare vDetNo		int;

		set vErrorLevel := 100100;
		-- Read Json!
		set vProId	:= GetProId(json_unquote(json_extract(pInput, '$.PROEMAIL')),'Y');
		set vDtgId	:= GetDtgId('PROFILE_STORES', 'Y');
		set vDetNo	:= nullif(json_unquote(json_extract(pInput, '$.DETNO')),'null');

		set vErrorLevel := 100110;
		-- Select DetailType
		select	DtpId,DtpDtgId
		into	vDtpId,vDtpDtgId
		from	PurrDetailTypes
		where	DtpSDesc = json_unquote(json_extract(pInput, '$.DTPSDESC'));

		set vErrorLevel := 100120;
		-- If Detailtypegroup not PROFILE_STORES throw exception!
		if vDtpDtgId != vDtgId then
			call ThrowError(concat('Detailtype (DtpId=',cast(vDtpId as char),') does not have a valid type group (DtgId=',cast(vDtgId as char),')!'));
		end if;		

		set vErrorLevel := 100300;
		-- Delete Store!
		delete	from PurrDetails
		where	DetDtpId = vDtpId
		and		DetPK = vProId
		and		(DetNo = vDetNo or vDetNo is null);

		set vErrorLevel := 100400;
		-- No store deleted?
		if row_count() = 0 then
			call ThrowError(concat('No store was found for ProId=',cast(vProId as char),';DtpId=',cast(vDtpId as char),';DetNo=',cast(vDetNo as char)));
		end if;

		set vErrorLevel := 100500;
		-- Update ProfileStore Numbers!
		if vDetNo is not null then
			update	PurrDetails
			set		DetLmDate = current_timestamp(),
					DetNo = DetNo - 1
			where	DetDtpId = vDtpId
			and		DetPK = vProId
			and		DetNo > vDetNo;
		end if;

		set vErrorLevel := 100600;
		-- Commit!
		commit;

		set vErrorLevel := 100700;
		-- Set Result!
		set pOutput := json_set('{}','$.STATE','OK');
	end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;