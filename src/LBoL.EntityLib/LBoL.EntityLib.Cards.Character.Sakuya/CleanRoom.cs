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

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class CleanRoom : Card
{
	private Card oneTargetHand;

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
		if (precondition != null)
		{
			Card card = ((SelectHandInteraction)precondition).SelectedCards[0];
			if (card != null)
			{
				yield return new DiscardAction(card);
			}
		}
		else if (oneTargetHand != null)
		{
			yield return new DiscardAction(oneTargetHand);
			oneTargetHand = null;
		}
		yield return new DrawManyCardAction(Value1);
		List<Card> source = Battle.HandZone.Where((Card c) => c.CardType != CardType.Status && c.CardType != CardType.Misfortune && c.CanUpgrade).ToList();
		yield return new UpgradeCardsAction(source.SampleManyOrAll(Value2, GameRun.BattleRng));
	}
}
