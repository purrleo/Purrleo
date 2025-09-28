use Purrleo;
-- -------------------------------------------------------------------
-- 02.05.01_DownloadProfileStore.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Download a given profiles (ProEmail) store (DtpSDesc/DetNo).		--
-- -------------------------------------------------------------------
create procedure DownloadProfileStore(inout pMetaData longtext, out pBody longblob)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002501';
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
		-- Parameters
		declare	vProId		int;
		declare vLoginState	varchar(20);
		declare vDetId		int;
		declare vDetNo		int;
		declare vDtpSDesc	varchar(20);
		declare vFtyKey		varchar(20);

		set vErrorLevel := 100000;
		-- Login!
		call LoginInternal(pMetaData,vProId,vLoginState);

		set vErrorLevel := 100001;
		-- Check Login State!
		if vLoginState != 'OK' then
			set pMetaData := json_set('{}', '$.STATE', vLoginState);
			leave main_block;
		end if;

		set vErrorLevel := 200000;
		-- Read Json!
		set vDetNo		:= json_extract(pMetaData, '$.DETNO');
		set vDtpSDesc	:= json_unquote(json_extract(pMetaData, '$.DTPSDESC'));

		set vErrorLevel := 300000;
		-- Select Profile Store Detail!
		select	DetId,DetValueB,FtyKey
		into	vDetId,pBody,vFtyKey
		from	PurrDetails
		join	PurrDetailTypes			on (DtpId = DetDtpId and DtpSDesc = vDtpSDesc)
		join	PurrDetailTypeGroups	on (DtgId = DtpDtgId and DtgSDesc = 'PROFILE_STORES')
		join	PurrDetailScopes		on (DscId = DetDscId and DscTabName = 'PURRPROFILES')
		join	PurrFileTypes			on (FtyId = DetFtyId)
		where	DetPK = vProId
		and		DetNo = vDetNo;

		set vErrorLevel := 400000;
		-- Set Result MetaData
		if vDetId is not null then
			set pMetaData := json_set('{}', '$.STATE', 'OK');
			set pMetaData := json_set(pMetaData, '$.FTYKEY', vFtyKey);
		else
			set pMetaData := json_set('{}', '$.STATE', 'ERROR');
		end if;
	end;
end;