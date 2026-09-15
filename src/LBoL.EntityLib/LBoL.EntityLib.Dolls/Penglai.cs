using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class Penglai : Doll
{
	public override int? DownCounter => CalculateDamage(Damage);

	public Penglai()
	{
		TargetType = TargetType.SingleEnemy;
		GunName = "Simple1";
	}

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		DeltaDamage += Value1;
		yield break;
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new DamageAction(Owner, Battle.LowestHpEnemy, Damage, "Simple1");
			if (!Battle.BattleShouldEnd)
			{
				yield return new GainManaAction(Mana);
			}
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new DamageAction(Owner, selector.SelectedEnemy, Damage, "Simple1");
			if (!Battle.BattleShouldEnd)
			{
				yield return new GainManaAction(Mana);
				yield return new RemoveDollAction(this);
			}
		}
	}
}
