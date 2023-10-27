using System;

namespace LBoL.Core;

[Flags]
public enum PuzzleFlag
{
	None = 0,
	HalfDrug = 1,
	LowMaxHp = 2,
	StartMisfortune = 4,
	LowStageRegen = 8,
	LowUpgradeRate = 0x10,
	PayForUpgrade = 0x20,
	NightMana = 0x40,
	PoorBoss = 0x80,
	LowPower = 0x100,
	ShopPriceRise = 0x200
}
