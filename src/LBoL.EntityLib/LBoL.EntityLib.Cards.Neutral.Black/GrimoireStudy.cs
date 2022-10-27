using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;
using LBoL.EntityLib.StatusEffects.Neutral.Black;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class GrimoireStudy : Card
{
	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return pooledMana;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Value1 > 0)
		{
			yield return SacrificeAction(Value1);
		}
		if (IsUpgraded)
		{
			yield return new AddCardsToHandAction(Library.CreateCard<PManaCard>());
		}
		int num = SynergyAmount(consumingMana, ManaColor.Any);
		if (num > 0)
		{
			yield return BuffAction<GrimoireStudySe>(0, num);
		}
	}
}
