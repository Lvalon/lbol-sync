using System;

namespace LBoL.Core;

[Flags]
public enum PuzzleFlag
{
	None = 0,
	HalfDrug = 1,
	LowStageRegen = 2,
	PoorBoss = 4,
	LowMaxHp = 8,
	LowUpgradeRate = 0x10,
	ShopPriceRise = 0x20,
	StartMisfortune = 0x40
}
