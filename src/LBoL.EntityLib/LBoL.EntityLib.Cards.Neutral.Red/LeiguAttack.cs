using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class LeiguAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<EnemyUnit> enemiesInShield = (from enemy in selector.GetEnemies(Battle)
			where enemy.Block > 0 || enemy.Shield > 0
			select enemy).ToList();
		yield return AttackAction(selector);
		List<EnemyUnit> list = enemiesInShield.Where((EnemyUnit enemy) => enemy.IsAlive).ToList();
		if (list.Count > 0)
		{
			yield return AttackAction(list, "Instant");
		}
	}
}
