use Purrleo;
-- -------------------------------------------------------------------
-- 04.05.01_InsertPurrProfileTypes.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											26.07.2024	--
-- Description:														--
-- Insert Profile Types!											--
-- -------------------------------------------------------------------
insert into PurrProfileTypes (PtyLmDate,PtyEDate,PtySDesc,PtyDesc,PtyType)
select current_timestamp(),MaxDate(),PtySDesc,PtyDesc,PtyType
from (
	select	'WEBPROFILEPRIV' as PtySDesc,'Web Profile Private' as PtyDesc,'P' as PtyType from dual union
	select	'WEBPROFILEBUSI' as PtySDesc,'Web Profile Business' as PtyDesc,'B' as PtyType from dual
) as ProfileTypes;