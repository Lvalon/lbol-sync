using System;

namespace LBoL.Core;

[Flags]
public enum PuzzleFlag
{
	None = 0,
	RegenShortage = 1,
	LowDrugEffect = 2,
	StartingCurse = 4,
	LowUpgradeRate = 8,
	ShopInflation = 0x10,
	LowMaxHealth = 0x20,
	UnfriendlyAdventure = 0x40
}
