using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Zuoshan : Exhibit
{
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 0)
			{
				return Id + "Inactive";
			}
			return Id;
		}
	}

	public override bool ShowCounter => false;

	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnBattleStarted(GameEventArgs args)
	{
		Counter = 0;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		Card card = args.Card;
		if (Counter == 0 && card.CardType != CardType.Tool)
		{
			Counter = 1;
			NotifyActivating();
			Card card2 = card.CloneBattleCard();
			card2.SetTurnCost(Mana);
			card2.IsExile = true;
			List<Card> cards = new List<Card> { card2 };
			yield return new AddCardsToHandAction(cards);
		}
	}
}
