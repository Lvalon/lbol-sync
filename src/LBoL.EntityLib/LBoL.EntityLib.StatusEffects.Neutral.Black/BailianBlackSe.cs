using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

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
		SetManaAndExile(Battle.EnumerateAllCards());
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnCardsAddedToDrawZone);
	}

	private void OnAddCard(CardsEventArgs args)
	{
		SetManaAndExile(args.Cards);
	}

	private void OnCardsAddedToDrawZone(CardsAddingToDrawZoneEventArgs args)
	{
		SetManaAndExile(args.Cards);
	}

	private void SetManaAndExile(IEnumerable<Card> cards)
	{
		List<Card> list = cards.Where((Card card) => card.CardType != CardType.Attack && card.CardType != CardType.Ability && card.BaseCost != ManaGroup.Empty).ToList();
		if (list.Count <= 0)
		{
			return;
		}
		NotifyActivating();
		foreach (Card item in list)
		{
			item.SetBaseCost(Mana);
			item.IsExile = true;
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool result = base.Stack(other);
		SetManaAndExile(Battle.EnumerateAllCards());
		return result;
	}
}
