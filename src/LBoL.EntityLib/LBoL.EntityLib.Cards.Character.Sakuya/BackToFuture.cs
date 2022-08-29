using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class BackToFuture : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = Battle.DrawZone.Reverse().ToList();
		List<Card> oriDiscard = Battle.DiscardZone.ToList();
		foreach (Card item in list)
		{
			if (item.Zone == CardZone.Draw)
			{
				yield return new MoveCardAction(item, CardZone.Discard);
			}
		}
		foreach (Card item2 in oriDiscard)
		{
			if (item2.Zone == CardZone.Discard)
			{
				yield return new MoveCardToDrawZoneAction(item2, DrawZoneTarget.Top);
			}
		}
		if (Value1 > 0)
		{
			yield return new DrawManyCardAction(Value1);
		}
	}
}
