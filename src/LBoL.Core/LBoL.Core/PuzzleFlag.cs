using System;

namespace LBoL.Core;

[Flags]
public enum PuzzleFlag
{
	None = 0,
	StartMisfortune = 1,
	HalfDrug = 2,
	LowStageRegen = 4,
	LowUpgradeRate = 8,
	LowPower = 0x10,
	PayForUpgrade = 0x20,
	NightMana = 0x40,
	PoorBoss = 0x80,
	LowMaxHp = 0x100,
	ShopPriceRise = 0x200
}
