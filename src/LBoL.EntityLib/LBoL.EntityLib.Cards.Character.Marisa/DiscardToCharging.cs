using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class DiscardToCharging : Card
{
	public override bool DiscardCard => true;

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, list.Count, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IReadOnlyList<Card> cards = ((SelectHandInteraction)precondition)?.SelectedCards;
		if (cards != null)
		{
			yield return new DiscardManyAction(cards);
			yield return BuffAction<Charging>(Value1 * cards.Count);
		}
	}
}
