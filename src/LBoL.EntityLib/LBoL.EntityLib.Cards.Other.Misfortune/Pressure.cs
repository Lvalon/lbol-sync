using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

[UsedImplicitly]
public sealed class Pressure : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand)
		{
			NotifyActivating();
			if (Battle.Player.Power > 0)
			{
				yield return new LosePowerAction(Value1);
			}
		}
	}
}
