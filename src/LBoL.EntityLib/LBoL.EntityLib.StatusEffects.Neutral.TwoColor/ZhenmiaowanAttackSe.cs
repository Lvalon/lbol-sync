using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class ZhenmiaowanAttackSe : StatusEffect
{
	public ManaGroup Mana => ManaGroup.Anys(1);

	[LocalizeProperty(IsDecorated = true)]
	[UsedImplicitly]
	private string ExtraDescription { get; set; }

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
		RecoveryMana(Battle.EnumerateAllCards());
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
			if (card.CardType == CardType.Skill)
			{
				if (flag)
				{
					NotifyActivating();
					flag = false;
				}
				card.AuraCost -= Mana;
			}
			if (card.CardType == CardType.Defense && Limit == 1)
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

	private void SetDefenseMana(IEnumerable<Card> cards)
	{
		bool flag = true;
		foreach (Card card in cards)
		{
			if (card.CardType == CardType.Defense)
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

	private void RecoveryMana(IEnumerable<Card> cards)
	{
		foreach (Card card in cards)
		{
			if (card.CardType == CardType.Skill)
			{
				card.AuraCost += Mana;
			}
			if (card.CardType == CardType.Defense && Limit == 1)
			{
				card.AuraCost += Mana;
			}
		}
	}

	public override bool Stack(StatusEffect other)
	{
		if (Limit == 0 && other.Limit == 1)
		{
			SetDefenseMana(Battle.EnumerateAllCards());
		}
		return base.Stack(other);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
