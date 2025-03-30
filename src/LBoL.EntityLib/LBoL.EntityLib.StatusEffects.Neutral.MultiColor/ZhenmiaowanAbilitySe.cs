using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

[UsedImplicitly]
public sealed class ZhenmiaowanAbilitySe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(Level);

	protected override void OnAdded(Unit unit)
	{
		SetMana(Battle.EnumerateAllCards());
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		HandleOwnerEvent(Battle.CardTransformed, OnCardTransformed);
	}

	protected override void OnRemoved(Unit unit)
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.AuraCost += Mana;
		}
	}

	private void OnAddCard(CardsEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void OnAddCardToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void OnCardTransformed(CardTransformEventArgs args)
	{
		SetMana(args.DestinationCard);
	}

	private void SetMana(Card card)
	{
		NotifyActivating();
		card.AuraCost -= Mana;
	}

	private void SetMana(IEnumerable<Card> cards)
	{
		bool flag = true;
		foreach (Card card in cards)
		{
			if (flag)
			{
				NotifyActivating();
				flag = false;
			}
			card.AuraCost -= Mana;
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool flag = base.Stack(other);
		if (flag)
		{
			IEnumerable<Card> enumerable = Battle.EnumerateAllCards();
			bool flag2 = true;
			foreach (Card item in enumerable)
			{
				if (flag2)
				{
					NotifyActivating();
					flag2 = false;
				}
				item.AuraCost -= ManaGroup.Anys(other.Level);
			}
		}
		return flag;
	}
}
