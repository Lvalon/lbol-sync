using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class JunkoNightmare : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count <= 0 || Value2 <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, Value2, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		List<Card> hand = Battle.HandZone.ToList();
		if (precondition != null)
		{
			foreach (Card selectedCard in ((SelectHandInteraction)precondition).SelectedCards)
			{
				hand.Remove(selectedCard);
			}
		}
		if (hand.Count > 0)
		{
			yield return new ExileManyCardAction(hand);
			yield return new AddCardsToHandAction(Library.CreateCards<CManaCard>(hand.Count));
		}
	}
}
