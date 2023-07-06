using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class Penglai : Doll
{
	[UsedImplicitly]
	public DamageInfo Damage1 => DamageInfo.Reaction(Value1);

	public override int? DownCounter => CalculateDamage(Damage1);

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new DamageAction(Owner, Battle.LowestHpEnemy, Damage1, "Simple1");
		}
	}
}
