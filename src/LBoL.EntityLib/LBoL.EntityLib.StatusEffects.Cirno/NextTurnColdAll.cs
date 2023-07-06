using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class NextTurnColdAll : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		NotifyActivating();
		int i = 0;
		while (true)
		{
			if (i < Level)
			{
				if (Battle.BattleShouldEnd)
				{
					break;
				}
				foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
				{
					yield return new ApplyStatusEffectAction<Cold>(allAliveEnemy);
				}
				i++;
				continue;
			}
			yield return new RemoveStatusEffectAction(this);
			break;
		}
	}
}
