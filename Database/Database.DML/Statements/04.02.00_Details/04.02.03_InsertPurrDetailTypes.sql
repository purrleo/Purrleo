use Purrleo;
-- -------------------------------------------------------------------
-- 04.02.03_InsertPurrDetailTypes.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert Detail Types!												--
-- -------------------------------------------------------------------
insert into PurrDetailTypes (DtpLmDate,DtpEDate,DtpDtgId,DtpSDesc,DtpDesc,DtpMaxAmount,DtpAllowedDscIds,DtpAllowedFtyIds,DtpLovId,DtpDataType)
select current_timestamp(),MaxDate(),DtpDtgId,DtpSDesc,DtpDesc,DtpMaxAmount,DtpAllowedDscIds,DtpAllowedFtyIds,DtpLovId,DtpDataType
from (
	
	-- PROFILE PICTURE
	select	GetDtgId('PROFILE_STORES','Y')					as DtpDtgId,
			'PROFILE_PICTURE'								as DtpSDesc,
			'Profile Picture'								as DtpDesc,
			1												as DtpMaxAmount,
			(select group_concat(cast(DscId as char), ',')
			 from	PurrDetailScopes
			 where	DscTabName in ('PURRPROFILES'))			as DtpAllowedDscIds,
			(select group_concat(cast(FtyId as char), ',')
			 from	PurrFileTypes
			 where	FtyKey in ('PLC'))						as DtpAllowedFtyIds,
			null											as DtpLovId,
			'B'												as DtpDataType
	from dual union

	-- DIARY STORE
	select	GetDtgId('PROFILE_STORES','Y')					as DtpDtgId,
			'DIARY_STORE'									as DtpSDesc,
			'Diary Storage'									as DtpDesc,
			1												as DtpMaxAmount,
			(select group_concat(cast(DscId as char), ',')
			 from	PurrDetailScopes
			 where	DscTabName in ('PURRPROFILES'))			as DtpAllowedDscIds,
			(select group_concat(cast(FtyId as char), ',')
			 from	PurrFileTypes
			 where	FtyKey in ('PLC'))						as DtpAllowedFtyIds,
			null											as DtpLovId,
			'B'												as DtpDataType
	from dual

	-- DIARY STORE

) as DetailTypes;