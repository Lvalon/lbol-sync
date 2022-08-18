using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class ReimuInstantSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(1);

	private int InternalCount { get; set; }

	protected override void OnAdded(Unit unit)
	{
		InternalCount = 2;
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.AuraCost += Mana;
		}
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		HandleOwnerEvent(Owner.TurnEnding, (UnitEventArgs _) =>
		{
			int internalCount = InternalCount - 1;
			InternalCount = internalCount;
			if (InternalCount == 0)
			{
				React(new RemoveStatusEffectAction(this));
			}
		});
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
}
