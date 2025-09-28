use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.02_MinDate.sql												--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Deterministic minimum date function-constant. 					--
-- -------------------------------------------------------------------
create function MinDate() returns datetime deterministic
begin
	return(str_to_date('01.01.1900 00:00:00', '%d.%m.%Y %H:%i:%s'));
end;