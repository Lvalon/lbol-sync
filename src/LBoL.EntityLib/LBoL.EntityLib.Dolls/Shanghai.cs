using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Alice;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class Shanghai : Doll
{
	public override int? DownCounter => CalculateDamage(Damage);

	private Unit Target
	{
		get
		{
			foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
			{
				if (allAliveEnemy.HasStatusEffect<ShanghaiTarget>())
				{
					return allAliveEnemy;
				}
			}
			return Battle.RandomAliveEnemy;
		}
	}

	public Shanghai()
	{
		TargetType = TargetType.SingleEnemy;
		GunName = "Simple1";
	}

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new DamageAction(Owner, Target, Damage, GunName);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new ApplyStatusEffectAction<ShanghaiTarget>(selector.SelectedEnemy);
		}
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new DamageAction(Owner, Target, Damage, GunName);
		}
	}
}
