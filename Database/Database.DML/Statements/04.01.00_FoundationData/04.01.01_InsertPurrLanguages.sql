use Purrleo;
-- -------------------------------------------------------------------
-- 04.02.01_InsertPurrLanguages.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert Languages!												--
-- -------------------------------------------------------------------
insert into PurrLanguages (LanLmDate, LanSDesc, LanDesc, LanCode)
select	current_timestamp(), LanSDesc, LanDesc, LanCode
from (
	select 'English'	as LanSDesc, 'English'	as LanDesc,'ENG' as LanCode from dual union
	select 'German'		as LanSDesc, 'Deutsch'	as LanDesc,'GER' as LanCode from dual
) as Languages;