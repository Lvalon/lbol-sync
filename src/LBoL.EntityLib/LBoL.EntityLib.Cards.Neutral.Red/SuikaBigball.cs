using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class SuikaBigball : Card
{
	public DamageInfo HalfDamage => Damage.MultiplyBy(0.5f);

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit target = selector.GetEnemy(Battle);
		yield return AttackAction(target);
		if (!Battle.BattleShouldEnd)
		{
			List<Unit> targets = Battle.EnemyGroup.Alives.Where((EnemyUnit enemy) => enemy != target).Cast<Unit>().ToList();
			yield return AttackAction(targets, "Instant", HalfDamage);
			if (!Battle.BattleShouldEnd)
			{
				yield return DebuffAction<FirepowerNegative>(Battle.Player, Value1);
			}
		}
	}
}
