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
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class KongMana : Card
{
	private Card oneTargetHand;

	public override Interaction Precondition()
	{
		if (!IsUpgraded)
		{
			return null;
		}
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
		if (IsUpgraded)
		{
			if (precondition != null)
			{
				Card card = ((SelectHandInteraction)precondition).SelectedCards[0];
				if (card != null)
				{
					yield return new ExileCardAction(card);
					yield return new GainManaAction(GetMana(card));
				}
			}
			else if (oneTargetHand != null)
			{
				yield return new ExileCardAction(oneTargetHand);
				yield return new GainManaAction(GetMana(oneTargetHand));
				oneTargetHand = null;
			}
		}
		else
		{
			List<Card> list = Battle.HandZone.Where((Card card2) => card2 != this).ToList();
			if (list.Count > 0)
			{
				Card card = list.Sample(GameRun.BattleRng);
				yield return new ExileCardAction(card);
				yield return new GainManaAction(GetMana(card));
			}
		}
		yield return new AddCardsToHandAction(Library.CreateCard<PManaCard>());
	}

	private ManaGroup GetMana(Card card)
	{
		if (!card.IsXCost)
		{
			return card.Cost.AnyToColorless();
		}
		return card.ConfigCost.AnyToColorless();
	}
}
