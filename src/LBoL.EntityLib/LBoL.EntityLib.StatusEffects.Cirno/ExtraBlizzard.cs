using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class ExtraBlizzard : StatusEffect
{
	[UsedImplicitly]
	public DamageInfo Damage => DamageInfo.Attack(Level, isAccuracy: true);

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
		yield return new DamageAction(Owner, Battle.AllAliveEnemies, Damage, "NoAni延长的冬日");
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
		{
			yield return new ApplyStatusEffectAction<Cold>(allAliveEnemy);
		}
		yield return new RemoveStatusEffectAction(this);
	}
}
