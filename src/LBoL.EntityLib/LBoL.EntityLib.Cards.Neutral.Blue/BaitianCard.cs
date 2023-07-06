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

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class BaitianCard : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.DiscardZone.ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		Card card = ((SelectCardInteraction)precondition)?.SelectedCards.FirstOrDefault();
		if (card != null)
		{
			yield return new MoveCardToDrawZoneAction(card, DrawZoneTarget.Top);
			card.DecreaseTurnCost(ManaGroup.FromComponents(card.Cost.EnumerateComponents().SampleManyOrAll(1, BattleRng)));
		}
	}
}
