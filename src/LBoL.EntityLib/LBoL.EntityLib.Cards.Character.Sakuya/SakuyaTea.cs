using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaTea : Card
{
	protected override string GetBaseDescription()
	{
		if (!DebutActive)
		{
			return GetExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		if (TriggeredAnyhow)
		{
			if (Value2 > 0)
			{
				yield return HealAction(Value2);
			}
			DecreaseBaseCost(Mana);
		}
	}
}
