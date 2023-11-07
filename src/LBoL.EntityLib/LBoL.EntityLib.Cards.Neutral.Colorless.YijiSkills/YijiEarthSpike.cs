using System.Collections.Generic;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Colorless.YijiSkills;

public sealed class YijiEarthSpike : OptionCard
{
	public override IEnumerable<BattleAction> TakeEffectActions()
	{
		yield return AttackAction(Battle.AllAliveEnemies);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (BattleAction item in DebuffAction<Weak>(Battle.AllAliveEnemies, 0, Value1))
		{
			yield return item;
		}
	}
}
