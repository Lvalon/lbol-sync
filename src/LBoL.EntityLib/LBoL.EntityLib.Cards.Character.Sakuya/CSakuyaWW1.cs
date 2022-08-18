using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class CSakuyaWW1 : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (!list.Empty())
		{
			return new SelectCardInteraction(1, Value1, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (precondition == null)
		{
			yield break;
		}
		foreach (Card selectedCard in ((SelectCardInteraction)precondition).SelectedCards)
		{
			selectedCard.SetBaseCost(ManaGroup.Anys(selectedCard.Cost.Amount));
		}
	}
}
