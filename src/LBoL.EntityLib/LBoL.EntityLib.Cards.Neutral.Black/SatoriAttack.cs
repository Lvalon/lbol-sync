using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class SatoriAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int attackCount = 0;
		if (PlayInTriggered)
		{
			EnemyUnit[] enemies = selector.GetEnemies(Battle);
			attackCount = enemies.Count((EnemyUnit enemy) => enemy.Intentions.Any((Intention i) => i.Type == IntentionType.Attack));
		}
		yield return AttackAction(selector);
		if (attackCount > 0)
		{
			yield return new CastBlockShieldAction(Battle.Player, new BlockInfo(Value1 * attackCount), BlockShieldType.Direct, cast: false);
		}
	}
}
