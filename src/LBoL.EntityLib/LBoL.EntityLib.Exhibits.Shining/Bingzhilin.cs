using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Bingzhilin : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType != CardType.Ability)
		{
			return;
		}
		List<Card> list = Battle.HandZone.Where((Card card) => !card.IsForbidden && card.Cost.Any > 0).ToList();
		if (list.Count > 0)
		{
			NotifyActivating();
			Card[] array = list.SampleManyOrAll(Value1, GameRun.BattleRng);
			foreach (Card obj in array)
			{
				obj.NotifyActivating();
				obj.DecreaseTurnCost(Mana);
			}
		}
	}
}
