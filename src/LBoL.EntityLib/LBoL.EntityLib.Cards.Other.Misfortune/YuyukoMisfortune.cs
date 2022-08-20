using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

[UsedImplicitly]
public sealed class YuyukoMisfortune : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Battle.Player.IsInTurn && Zone == CardZone.Hand && args.Card != this)
		{
			NotifyActivating();
			yield return LoseLifeAction(Value1);
		}
	}
}
