using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Intentions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class SatoriAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int attackCount = 0;
		if (TriggeredAnyhow)
		{
			EnemyUnit[] enemies = selector.GetEnemies(Battle);
			attackCount = enemies.Count((EnemyUnit enemy) => enemy.Intentions.Any((Intention i) => (i is AttackIntention || i is SpellCardIntention { Damage: not null }) ? true : false));
		}
		yield return AttackAction(selector);
		if (attackCount > 0)
		{
			yield return DefenseAction(cast: false);
		}
	}
}
