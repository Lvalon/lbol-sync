using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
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
		NotifyActivating();
		foreach (Card item in Battle.HandZone.ToList())
		{
			item.DecreaseTurnCost(Mana);
		}
	}
}
