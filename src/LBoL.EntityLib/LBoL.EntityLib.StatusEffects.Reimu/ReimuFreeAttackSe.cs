using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class ReimuFreeAttackSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana = ManaGroup.Empty;

	protected override void OnAdded(Unit unit)
	{
		CardToFree(Battle.EnumerateAllCards());
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
	}

	private void OnAddCardToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		CardToFree(args.Cards);
	}

	private void OnAddCard(CardsEventArgs args)
	{
		CardToFree(args.Cards);
	}

	private void CardToFree(IEnumerable<Card> cards)
	{
		foreach (Card card in cards)
		{
			if (card.CardType == CardType.Attack)
			{
				card.FreeBaseCost = true;
			}
		}
	}

	protected override void OnRemoved(Unit unit)
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (item.CardType == CardType.Attack)
			{
				item.FreeBaseCost = false;
			}
		}
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Attack)
		{
			int level = Level - 1;
			Level = level;
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
