using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class Qingshan : Card
{
	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new GainManaAction(Mana);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		List<Card> list = Battle.HandZone.Where((Card card) =>
		{
			CardType cardType = card.CardType;
			return cardType == CardType.Misfortune || cardType == CardType.Status;
		}).ToList();
		if (list.Count > 0)
		{
			Card[] cards = list.SampleManyOrAll(Value1, BattleRng);
			yield return new ExileManyCardAction(cards);
		}
	}
}
