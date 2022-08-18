using System;

namespace LBoL.Base;

[Flags]
public enum DurationDecreaseTiming
{
	Custom = 0,
	NormalTurnStart = 1,
	ExtraTurnStart = 2,
	TurnStart = NormalTurnStart | ExtraTurnStart,
	NormalTurnEnd = 0x10,
	ExtraTurnEnd = 0x20,
	TurnEnd = NormalTurnEnd | ExtraTurnEnd,
	RoundStart = 0x100,
	RoundEnd = 0x200
}
