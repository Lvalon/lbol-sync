using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceLaser : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		yield return DebuffAction<Cold>(selector.SelectedEnemy, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f);
		if (!IsUpgraded || Battle.BattleShouldEnd)
		{
			yield break;
		}
		EnemyUnit target = Battle.AllAliveEnemies.Where((EnemyUnit enemy) => enemy != selector.SelectedEnemy).SampleOrDefault(GameRun.BattleRng);
		if (target != null)
		{
			yield return AttackAction(target);
			if (!Battle.BattleShouldEnd)
			{
				yield return DebuffAction<Cold>(target, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f);
			}
		}
	}
}
