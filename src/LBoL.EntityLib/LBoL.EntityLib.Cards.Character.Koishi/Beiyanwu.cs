using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class Beiyanwu : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		Card card = Battle.HandZone.TryGetValue(HandIndexWhenPlaying - 1);
		Card card2 = Battle.HandZone.TryGetValue(HandIndexWhenPlaying);
		if (card != null)
		{
			list.Add(card);
		}
		if (card2 != null)
		{
			list.Add(card2);
		}
		int count = list.Count;
		if (count > 0)
		{
			yield return new ExileManyCardAction(list);
			yield return new GainManaAction(Mana * count);
			yield return new DrawManyCardAction(Value1 * count);
		}
	}
}
