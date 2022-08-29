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
public sealed class Dejavu : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, Value1, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> selectedCards = ((SelectHandInteraction)precondition).SelectedCards;
			if (selectedCards.Count > 0)
			{
				foreach (Card item in selectedCards)
				{
					yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Top);
				}
			}
		}
		yield return new DrawManyCardAction(Value1);
		yield return new GainManaAction(Mana);
	}
}
