using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Shop;

[UsedImplicitly]
public sealed class Guangjian : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Battle.EnemyGroup.EnemyType == EnemyType.Boss)
		{
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Value1);
		}
	}
}
