using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class RunAway : Card
{
	public override bool DiscardCard => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> hand = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (hand.Count > 0)
		{
			yield return new DiscardManyAction(hand);
			foreach (Card item in hand)
			{
				item.DecreaseTurnCost(Mana);
			}
		}
		yield return BuffAction<Graze>(Value1);
		if (Value2 > 0)
		{
			yield return new DrawManyCardAction(Value2);
		}
	}
}
