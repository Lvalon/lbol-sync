using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Neutral.Black;

public sealed class BailianBlackSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana
	{
		get
		{
			if (Limit != 1)
			{
				return ManaGroup.Anys(1);
			}
			return ManaGroup.Empty;
		}
	}

	protected override void OnAdded(Unit unit)
	{
		SetMana(Battle.EnumerateAllCards());
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnCardsAddedToDrawZone);
	}

	private void OnAddCard(CardsEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void OnCardsAddedToDrawZone(CardsAddingToDrawZoneEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void SetMana(IEnumerable<Card> cards)
	{
		Debug.Log(Mana);
		List<Card> list = cards.Where((Card card) => card.CardType != CardType.Attack && card.CardType != CardType.Ability && card.BaseCost != ManaGroup.Empty).ToList();
		if (list.Count <= 0)
		{
			return;
		}
		NotifyActivating();
		foreach (Card item in list)
		{
			item.SetBaseCost(Mana);
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool result = base.Stack(other);
		SetMana(Battle.EnumerateAllCards());
		return result;
	}
}
