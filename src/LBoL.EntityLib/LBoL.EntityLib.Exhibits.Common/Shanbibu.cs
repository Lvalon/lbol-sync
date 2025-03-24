using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Shanbibu : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			Active = true;
		}
		if (Battle.Player.TurnCounter == 2)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Graze>(Owner, Value1);
			Active = false;
			Blackout = true;
		}
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}
}
