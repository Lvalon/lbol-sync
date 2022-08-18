using System;

namespace LBoL.Core;

[Flags]
public enum CancelCause
{
	None = 0,
	Failure = 1,
	InvalidTarget = 2,
	HandFull = 4,
	EmptyDraw = 8,
	UserCanceled = 0x100,
	Reaction = 0x1000
}
