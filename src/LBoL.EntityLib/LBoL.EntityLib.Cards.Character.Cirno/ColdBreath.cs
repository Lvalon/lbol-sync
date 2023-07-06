using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class ColdBreath : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<EnemyUnit> list = Battle.AllAliveEnemies.Where((EnemyUnit enemy) => enemy.HasStatusEffect<Cold>()).ToList();
		if (list.NotEmpty())
		{
			yield return AttackAction(list.Sample(GameRun.BattleRng));
			yield return new GainManaAction(Mana);
		}
		else
		{
			yield return AttackAction(selector);
		}
		if (!Battle.BattleShouldEnd)
		{
			yield return new DrawManyCardAction(Value1);
		}
	}
}
