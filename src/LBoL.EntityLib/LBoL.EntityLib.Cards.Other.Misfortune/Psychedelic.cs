using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

[UsedImplicitly]
public sealed class Psychedelic : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnTurnEnding);
	}

	private IEnumerable<BattleAction> OnTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand)
		{
			NotifyActivating();
			yield return LoseLifeAction(Value1);
			yield return new GainPowerAction(Value2);
		}
	}
}
