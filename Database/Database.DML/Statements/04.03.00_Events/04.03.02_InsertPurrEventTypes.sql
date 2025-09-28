use Purrleo;
-- -------------------------------------------------------------------
-- 04.03.02_InsertPurrEventTypes.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert Event Types!												--
-- -------------------------------------------------------------------
insert into PurrEventTypes (EtyLmDate,EtyEDate,EtySDesc,EtyDesc,EtyAllowedEscIds)
select current_timestamp(),MaxDate(),EtySDesc,EtyDesc,EtyAllowedEscIds
from (
	select	'PROFILE_CREATED'								as EtySDesc,
			'A new profile was created'						as EtyDesc,
			(select	group_concat(cast(EscId as char), ',')
			 from	PurrEventScopes
			 where	EscTabName in ('PURRPROFILES'))			as EtyAllowedEscIds
	from	dual
) EventTypes