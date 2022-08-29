using System;
using JetBrains.Annotations;

namespace LBoL.Base;

[Flags]
public enum DurationDecreaseTiming
{
	[UsedImplicitly]
	Custom = 0,
	NormalTurnStart = 1,
	ExtraTurnStart = 2,
	[UsedImplicitly]
	TurnStart = NormalTurnStart | ExtraTurnStart,
	EndTurnForRound = 0x10,
	EndTurnForExtra = 0x20,
	[UsedImplicitly]
	TurnEnd = EndTurnForRound | EndTurnForExtra,
	RoundStart = 0x100,
	RoundEnd = 0x200
}
