using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class IceCrystal : Doll
{
	protected override IEnumerable<BattleAction> ActiveActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new ApplyStatusEffectAction<Cold>(Battle.RandomAliveEnemy);
		}
	}
}
