use Purrleo;
-- -------------------------------------------------------------------
-- 04.03.03_InsertPurrEventStates.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Insert Event States!												--
-- -------------------------------------------------------------------
insert into PurrEventStates (EstLmDate,EstEDate,EstEtyId,EstSDesc,EstDesc,EstState)
select current_timestamp(),MaxDate(),EstEtyId,EstSDesc,EstDesc,EstState
from (
	-- EventType PROFILE_CREATED
	select	(select EtyId from PurrEventTypes where EtySDesc = 'PROFILE_CREATED')	as EstEtyId,
			'CREATED'																as EstSDesc,
			'Profile has been created'												as EstDesc,
			'D'																		as EstState
	from	dual
	union
	select	(select EtyId from PurrEventTypes where EtySDesc = 'PROFILE_CREATED')	as EstEtyId,
			'TOVERIFY'																as EstSDesc,
			'Profile verification outstanding'										as EstDesc,
			'P'																		as EstState
	from	dual
	union
	select	(select EtyId from PurrEventTypes where EtySDesc = 'PROFILE_CREATED')	as EstEtyId,
			'VERIFIED'																as EstSDesc,
			'Profile verified'														as EstDesc,
			'C'																		as EstState
	from	dual
	union
	select	(select EtyId from PurrEventTypes where EtySDesc = 'PROFILE_CREATED')	as EstEtyId,
			'NOT VERIFIED'															as EstSDesc,
			'Profile not verified'													as EstDesc,
			'F'																		as EstState
	from	dual
) EventStates;