using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class QuickAct1 : JadeBox
{
	protected override void OnAdded()
	{
		HandleGameRunEvent(GameRun.StageEntered, OnStageEntered);
	}

	private void OnStageEntered(GameEventArgs args)
	{
		GameRun.Damage(Mathf.RoundToInt((float)(GameRun.Player.Hp * Value1) / 100f), DamageType.HpLose, isSelf: true);
	}

	protected override void OnEnterBattle()
	{
		if (GameRun.CurrentStation.Act == 1)
		{
			ReactBattleEvent(Battle.BattleStarted, OnBattleStated);
		}
	}

	private IEnumerable<BattleAction> OnBattleStated(GameEventArgs args)
	{
		foreach (EnemyUnit alife in Battle.EnemyGroup.Alives)
		{
			if (alife.IsAlive && alife.Hp > 1)
			{
				yield return new DamageAction(alife, alife, DamageInfo.HpLose((float)alife.Hp / 2f));
			}
		}
	}
}
