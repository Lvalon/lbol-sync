using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class HuoshuPiyi : Exhibit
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
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		NotifyActivating();
		yield return new CastBlockShieldAction(Owner, 0, Value1);
		yield return new ApplyStatusEffectAction<Firepower>(Owner, Value2);
	}
}
