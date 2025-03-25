using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Heilianhua : Exhibit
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
		yield return new GainManaAction(Mana);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
