namespace LBoL.Core;

public enum CancelCause
{
	None = 0,
	Failure = 1,
	InvalidTarget = 2,
	HandFull = 3,
	ZoneFull = 4,
	EmptyDraw = 5,
	AlreadyExiled = 6,
	DollSlotFull = 7,
	DollSlotEmpty = 8,
	UserCanceled = 10,
	Reaction = 4096
}
