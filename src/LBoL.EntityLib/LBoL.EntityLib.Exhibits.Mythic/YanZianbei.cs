using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class YanZianbei : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		if (GameRun.Difficulty == GameDifficulty.Easy)
		{
			GameRun.TrueEndingBlockers.Add(this);
		}
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.TrueEndingBlockers.Remove(this);
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnTurnStarted);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs arg)
	{
		NotifyActivating();
		yield return new HealAction(Owner, Owner, Value1);
	}
}
