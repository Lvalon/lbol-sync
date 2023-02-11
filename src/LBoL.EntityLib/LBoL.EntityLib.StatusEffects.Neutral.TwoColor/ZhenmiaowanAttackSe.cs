using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class ZhenmiaowanAttackSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(Level);

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Limit != 1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		SetMana(Battle.EnumerateAllCards());
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
	}

	protected override void OnRemoved(Unit unit)
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (Limit == 1 || item.CardType == CardType.Skill)
			{
				item.AuraCost += Mana;
			}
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

	private void SetMana(IEnumerable<Card> cards)
	{
		bool flag = true;
		foreach (Card card in cards)
		{
			if (Limit == 1 || card.CardType == CardType.Skill)
			{
				if (flag)
				{
					NotifyActivating();
					flag = false;
				}
				card.AuraCost -= Mana;
			}
		}
	}

	public override bool Stack(StatusEffect other)
	{
		IEnumerable<Card> enumerable = Battle.EnumerateAllCards();
		bool flag = true;
		foreach (Card item in enumerable)
		{
			if (Limit == 1 || item.CardType == CardType.Skill)
			{
				if (flag)
				{
					NotifyActivating();
					flag = false;
				}
				item.AuraCost -= ManaGroup.Anys(other.Level);
			}
			else if (other.Limit == 1)
			{
				if (flag)
				{
					NotifyActivating();
					flag = false;
				}
				item.AuraCost -= ManaGroup.Anys(Level + other.Level);
			}
		}
		return base.Stack(other);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
