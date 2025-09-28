use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.01_MaxDate.sql												--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Deterministic maximum date function-constant. 					--
-- -------------------------------------------------------------------
create function MaxDate() returns datetime deterministic
begin
	return(str_to_date('31.12.4000 00:00:00', '%d.%m.%Y %H:%i:%s'));
end;