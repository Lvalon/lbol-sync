namespace LBoL.Core;

public enum CancelCause
{
	None = 0,
	Failure = 1,
	InvalidTarget = 2,
	HandFull = 3,
	ZoneFull = 4,
	EmptyDraw = 5,
	DollSlotFull = 6,
	DollSlotEmpty = 7,
	UserCanceled = 10,
	Reaction = 4096
}
