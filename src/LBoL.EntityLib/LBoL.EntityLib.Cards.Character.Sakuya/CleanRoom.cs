using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class CleanRoom : Card
{
	private Card oneTargetHand;

	public override bool DiscardCard => true;

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count == 1)
		{
			oneTargetHand = list[0];
		}
		if (list.Count <= 1)
		{
			return null;
		}
		return new SelectHandInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card discard = null;
		if (precondition != null)
		{
			Card card = ((SelectHandInteraction)precondition).SelectedCards[0];
			if (card != null)
			{
				yield return new DiscardAction(card);
				discard = card;
			}
		}
		else if (oneTargetHand != null)
		{
			yield return new DiscardAction(oneTargetHand);
			discard = oneTargetHand;
			oneTargetHand = null;
		}
		yield return new DrawManyCardAction(Value1);
		if (discard is Knife)
		{
			yield return UpgradeAllHandsAction();
		}
		else
		{
			yield return UpgradeRandomHandAction(Value2);
		}
	}
}
