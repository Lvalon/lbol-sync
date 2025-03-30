using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Marisa;

[UsedImplicitly]
public sealed class ManaFreezed : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(Level);

	private bool Active { get; set; }

	private int ActiveLevel { get; set; }

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		HandleOwnerEvent(Battle.CardTransformed, OnCardTransformed);
		HandleOwnerEvent(Battle.Player.TurnStarting, OnTurnStarting);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnAddCard(CardsEventArgs args)
	{
		if (Active)
		{
			Card[] cards = args.Cards;
			for (int i = 0; i < cards.Length; i++)
			{
				cards[i].AuraCost += Mana;
			}
		}
	}

	private void OnAddCardToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		if (Active)
		{
			Card[] cards = args.Cards;
			for (int i = 0; i < cards.Length; i++)
			{
				cards[i].AuraCost += Mana;
			}
		}
	}

	private void OnCardTransformed(CardTransformEventArgs args)
	{
		if (Active)
		{
			args.DestinationCard.AuraCost += Mana;
		}
	}

	private void OnTurnStarting(UnitEventArgs args)
	{
		NotifyActivating();
		if (Active)
		{
			return;
		}
		Active = true;
		ActiveLevel = Level;
		foreach (Card item in Battle.EnumerateAllCards())
		{
			NotifyActivating();
			item.AuraCost += Mana;
		}
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (!Active)
		{
			return;
		}
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.AuraCost -= ManaGroup.Anys(ActiveLevel);
		}
		Active = false;
		ActiveLevel = 0;
	}

	protected override void OnRemoved(Unit unit)
	{
		if (!Active)
		{
			return;
		}
		foreach (Card item in unit.Battle.EnumerateAllCards())
		{
			item.AuraCost -= ManaGroup.Anys(ActiveLevel);
		}
		Active = false;
		ActiveLevel = 0;
	}
}
