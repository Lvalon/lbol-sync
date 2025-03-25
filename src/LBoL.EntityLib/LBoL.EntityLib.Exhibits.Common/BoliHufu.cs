using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class BoliHufu : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			Blackout = true;
		});
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		NotifyActivating();
		yield return new ApplyStatusEffectAction<Amulet>(Owner, Value1);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
