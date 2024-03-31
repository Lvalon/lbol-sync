using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Shenlings;

[UsedImplicitly]
public sealed class ShenlingPurple : Shenling
{
	protected override IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		foreach (BattleAction item in base.OnBattleStarted(arg))
		{
			yield return item;
		}
		yield return new ApplyStatusEffectAction<ShenlingHp>(this, Count1);
	}
}
