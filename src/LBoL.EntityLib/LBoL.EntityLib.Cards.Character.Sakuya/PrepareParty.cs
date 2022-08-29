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
public sealed class PrepareParty : Card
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
		yield return DefenseAction();
		if (precondition == null)
		{
			yield break;
		}
		IReadOnlyList<Card> cards = ((SelectHandInteraction)precondition).SelectedCards;
		if (cards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in cards)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Top);
		}
		yield return new DrawManyCardAction(cards.Count);
	}
}
