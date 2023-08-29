using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class CirnoG : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		Card card = args.Card;
		if (card.CardType == CardType.Friend && card.Summoning)
		{
			NotifyActivating();
			yield return new AddCardsToHandAction(Library.CreateCards<SummerFlower>(Value1));
		}
	}
}
