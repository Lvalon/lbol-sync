using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn;

[UsedImplicitly]
public sealed class TimeIsLimited : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(Level);

	protected override void OnAdded(Unit unit)
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.AuraCost += Mana;
		}
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		HandleOwnerEvent(Battle.CardTransformed, OnCardTransformed);
		ReactOwnerEvent(Battle.AllEnemyTurnStarting, OnAllEnemyTurnStarting);
	}

	public override bool Stack(StatusEffect other)
	{
		bool flag = base.Stack(other);
		if (flag)
		{
			foreach (Card item in Battle.EnumerateAllCards())
			{
				item.AuraCost += ManaGroup.Anys(other.Level);
			}
		}
		return flag;
	}

	protected override void OnRemoved(Unit unit)
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.AuraCost -= Mana;
		}
	}

	private void OnAddCard(CardsEventArgs args)
	{
		Card[] cards = args.Cards;
		for (int i = 0; i < cards.Length; i++)
		{
			cards[i].AuraCost += Mana;
		}
	}

	private void OnAddCardToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		Card[] cards = args.Cards;
		for (int i = 0; i < cards.Length; i++)
		{
			cards[i].AuraCost += Mana;
		}
	}

	private void OnCardTransformed(CardTransformEventArgs args)
	{
		args.DestinationCard.AuraCost += Mana;
	}

	private IEnumerable<BattleAction> OnAllEnemyTurnStarting(GameEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
