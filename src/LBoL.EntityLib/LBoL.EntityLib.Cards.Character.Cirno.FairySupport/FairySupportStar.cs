using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportStar : FairySupport
{
	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		EnemyUnit target = Battle.RandomAliveEnemy;
		int? duration = Value1 * times;
		yield return new ApplyStatusEffectAction<Vulnerable>(target, null, duration);
		duration = Value1 * times;
		yield return new ApplyStatusEffectAction<Weak>(target, null, duration);
		yield return new ApplyStatusEffectAction<LockedOn>(target, Value2 * times);
	}
}
