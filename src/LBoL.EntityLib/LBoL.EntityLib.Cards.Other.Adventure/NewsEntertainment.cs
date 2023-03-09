using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Adventure;

[UsedImplicitly]
public sealed class NewsEntertainment : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int num = Battle.MaxHand - Battle.HandZone.Count;
		if (num > 0)
		{
			yield return new DrawManyCardAction(num);
		}
	}
}
