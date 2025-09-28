use Purrleo;
-- -------------------------------------------------------------------
-- 04.01.10_InsertPurrLogTypes.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert Log Types!												--
-- -------------------------------------------------------------------
insert into PurrLogTypes (LtyLmDate,LtySDesc,LtyDesc)
select current_timestamp(),LtySDesc,LtyDesc
from (
	select	'PROSERV_SESSION'									as LtySDesc,
			'Session-Logs from the profile service.'			as LtyDesc
	from	dual
	union
	select	'PROSTOSERV_SESSION'								as LtySDesc,
			'Session-Logs from the profile storage service.'	as LtyDesc
	from	dual
) as LogTypes;