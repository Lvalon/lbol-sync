using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class GlacialPlatingSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(Level);

	private bool Active { get; set; }

	private int ActiveLevel { get; set; }

	public int TotalTemp => Level * 3;

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		ReactOwnerEvent(Battle.Player.TurnStarting, OnTurnStarting);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnTurnStarting(UnitEventArgs args)
	{
		NotifyActivating();
		if (!Active)
		{
			Active = true;
			ActiveLevel = Level;
			foreach (Card item in Battle.EnumerateAllCards())
			{
				NotifyActivating();
				item.AuraCost += Mana;
			}
		}
		yield return new ApplyStatusEffectAction<TempFirepower>(Owner, TotalTemp);
		yield return new ApplyStatusEffectAction<TempSpirit>(Owner, TotalTemp);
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
}
