using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class Bat : BatOrigin
{
	protected override IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		foreach (BattleAction item in base.OnBattleStarted(arg))
		{
			yield return item;
		}
		yield return PerformAction.Chat(this, "Chat.NoAnimation".Localize(), 3f, 1f);
	}
}
