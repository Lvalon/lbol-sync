using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class TakaneDefense : Card
{
	[UsedImplicitly]
	public override BlockInfo Block => CalculateBlock(PendingManaUsage);

	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return pooledMana;
	}

	private BlockInfo CalculateBlock(ManaGroup? manaGroup)
	{
		if (manaGroup.HasValue)
		{
			ManaGroup valueOrDefault = manaGroup.GetValueOrDefault();
			if (!valueOrDefault.IsEmpty)
			{
				return new BlockInfo(RawBlock + (SynergyAmount(valueOrDefault, ManaColor.Any) - 1) * Value1);
			}
		}
		return new BlockInfo(RawBlock);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
	}
}
