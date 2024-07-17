using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class BestFriend : Card
{
	public override ManaGroup? PlentifulMana => Mana;

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!PlentifulHappenThisTurn)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card != this && card.CardType == CardType.Friend).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IReadOnlyList<Card> readOnlyList = ((SelectHandInteraction)precondition)?.SelectedCards;
		if (readOnlyList == null)
		{
			yield break;
		}
		foreach (Card item in readOnlyList)
		{
			item.NotifyActivating();
			item.Loyalty += 9;
		}
	}
}
