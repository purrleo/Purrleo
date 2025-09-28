-- -------------------------------------------------------------------
-- 04.02.02_InsertPurrDetailTypeGroups.sql							--
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Insert Detail Type Groups!										--
-- -------------------------------------------------------------------
insert into PurrDetailTypeGroups (DtgLmDate,DtgEDate,DtgSDesc,DtgDesc)
select current_timestamp(),MaxDate(),DtgSDesc,DtgDesc
from (
	select 'PROFILE_STORES' as DtgSDesc, 'Profile storage detailtypes' as DtgDesc from dual
) as DetailTypeGroups;