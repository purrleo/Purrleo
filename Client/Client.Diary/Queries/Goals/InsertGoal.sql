insert into PurrGoals
(
	GoaLmDate,
	GoaDesc,
	GoaAmount,
	GoaQuantity,
	GoaBDate,
	GoaEDate,
	GoaGtyId
)
values
(
	$sysdate,
	$GoaDesc,
	$GoaAmount,
	$GoaQuantity,
	$GoaBDate,
	$GoaEDate,
	(select	GtyId
	 from	PurrGoalTypes
	 where	GtyNo = $GtyNo)
);