using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class XijianSan : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.Player.TurnCounter == 2)
		{
			Active = true;
		}
		if (Battle.Player.TurnCounter == 3)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, Owner, Value1, 0);
			yield return new GainManaAction(Mana);
			Active = false;
			Blackout = true;
		}
	}
}
