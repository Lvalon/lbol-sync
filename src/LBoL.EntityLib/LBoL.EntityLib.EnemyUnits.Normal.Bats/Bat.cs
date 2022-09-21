using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;

namespace LBoL.EntityLib.EnemyUnits.Normal.Bats;

[UsedImplicitly]
public sealed class Bat : BatOrigin
{
	protected override IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		foreach (BattleAction item in base.OnBattleStarted(arg))
		{
			yield return item;
		}
	}
}
