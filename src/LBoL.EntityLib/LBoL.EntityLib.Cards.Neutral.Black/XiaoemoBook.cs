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

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class XiaoemoBook : Card
{
	private Card _oneTargetHand;

	protected override string GetBaseDescription()
	{
		if (!DebutActive)
		{
			return GetExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count == 1)
		{
			_oneTargetHand = list[0];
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
				yield return new ExileCardAction(card);
			}
		}
		else if (_oneTargetHand != null)
		{
			yield return new ExileCardAction(_oneTargetHand);
			_oneTargetHand = null;
		}
		yield return new DrawManyCardAction(Value1);
		if (TriggeredAnyhow)
		{
			yield return new AddCardsToHandAction(Library.CreateCard<BManaCard>());
		}
	}
}
