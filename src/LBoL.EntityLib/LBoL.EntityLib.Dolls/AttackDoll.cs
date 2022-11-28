using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class AttackDoll : Doll
{
	[UsedImplicitly]
	public DamageInfo Damage1 => DamageInfo.Reaction(Value1);

	[UsedImplicitly]
	public DamageInfo Damage2 => DamageInfo.Reaction(Value2);

	public override int? DownCounter => CalculateDamage(Damage1);

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		NotifyPassiveActivating();
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, Damage1);
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		NotifyActiveActivating();
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, Damage2);
	}
}
