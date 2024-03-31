using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class SanaeRestart : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, list.Count, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		if (precondition != null)
		{
			list.AddRange(((SelectHandInteraction)precondition).SelectedCards);
		}
		List<Card> list2 = list.Concat(Battle.DiscardZone).ToList();
		foreach (Card item in list2)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Top);
		}
		yield return new ReshuffleAction();
		yield return new DrawManyCardAction(Value1);
		yield return new GainManaAction(Mana);
	}
}
