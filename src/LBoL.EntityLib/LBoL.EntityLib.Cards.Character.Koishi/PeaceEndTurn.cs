using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PeaceEndTurn : Card
{
	public override Interaction Precondition()
	{
		if (Value1 <= 0)
		{
			return null;
		}
		IEnumerable<Card> source;
		if (!IsUpgraded)
		{
			IEnumerable<Card> handZone = Battle.HandZone;
			source = handZone;
		}
		else
		{
			source = Battle.HandZone.Concat(Battle.DiscardZone);
		}
		List<Card> list = source.Where((Card card) => card != this).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(0, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> cards = ((SelectCardInteraction)precondition).SelectedCards;
			foreach (Card item in cards)
			{
				if (item.Zone == CardZone.Discard)
				{
					yield return new MoveCardAction(item, CardZone.Hand);
				}
			}
			foreach (Card item2 in cards)
			{
				if (item2.Zone == CardZone.Hand && !item2.IsRetain && !item2.Summoned)
				{
					item2.IsTempRetain = true;
				}
			}
		}
		yield return BuffAction<MoodPeace>();
		yield return new RequestEndPlayerTurnAction();
	}
}
