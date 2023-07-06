using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class WhiteWorldSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		NotifyActivating();
		for (int i = 0; i < Level; i++)
		{
			if (Battle.BattleShouldEnd)
			{
				break;
			}
			foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
			{
				yield return new ApplyStatusEffectAction<Cold>(allAliveEnemy);
			}
		}
	}
}
