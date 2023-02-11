using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Blue;

public sealed class YonglinCardSe : StatusEffect
{
	private bool _active;

	[UsedImplicitly]
	public ManaGroup Mana
	{
		get
		{
			if (Limit != 1)
			{
				return ManaGroup.Anys(2);
			}
			return ManaGroup.Anys(1);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		_active = false;
	}

	private void OnPlayerTurnStarting(UnitEventArgs args)
	{
		_active = true;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		Card card = args.Card;
		if (_active && card != SourceCard && card.CardType != CardType.Tool)
		{
			_active = false;
			NotifyActivating();
			List<Card> list = new List<Card>();
			for (int i = 0; i < Level; i++)
			{
				Card card2 = card.CloneBattleCard();
				card2.SetTurnCost(Mana);
				card2.IsExile = true;
				card2.IsEthereal = true;
				list.Add(card2);
			}
			yield return new AddCardsToHandAction(list);
		}
	}
}
