using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class ChargeDoll : Doll
{
	protected override IEnumerable<BattleAction> PassiveActions()
	{
		Counter += Config.InitCounter.Value;
		yield break;
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, DamageInfo.Reaction(Counter.Value));
	}
}
