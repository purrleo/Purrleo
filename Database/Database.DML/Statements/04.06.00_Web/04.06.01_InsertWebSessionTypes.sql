use Purrleo;
-- -------------------------------------------------------------------
-- 04.06.01_InsertWebSessionTypes.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											26.08.2024	--
-- Description:														--
-- Insert WebSession Types!											--
-- -------------------------------------------------------------------
insert into PurrWebSessionTypes(WstLmDate,WstEDate,WstKey,WstInitialSeconds,WstExtendSeconds,WstCountdownSeconds,WstMaxSeconds)
select current_timestamp(),MaxDate(),WstKey,WstInitialSeconds,WstExtendSeconds,WstCountdownSeconds,WstMaxSeconds
from (
	select	'PROFILE_SESSION'	as WstKey,
			900					as WstInitialSeconds,
			900					as WstExtendSeconds,
			120					as WstCountdownSeconds,
			3600				as WstMaxSeconds
	from	dual
) as WebSessionTypes;