using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ZheyangSan : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 2)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, Owner, Value1, 0);
			yield return new ApplyStatusEffectAction<TempFirepower>(Owner, Value2);
			Blackout = true;
		}
		Active = Battle.Player.TurnCounter == 1;
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}
}
