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
	protected override IEnumerable<BattleAction> PassiveActions()
	{
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, DamageInfo.Reaction(Value1));
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, DamageInfo.Reaction(Value2));
	}
}
