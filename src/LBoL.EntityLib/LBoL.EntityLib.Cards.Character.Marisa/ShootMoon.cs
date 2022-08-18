using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class ShootMoon : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit selectedEnemy = selector.SelectedEnemy;
		bool flag = selectedEnemy.Intentions.Any((Intention i) => i.Type == IntentionType.Attack);
		yield return AttackAction(selectedEnemy);
		if (flag)
		{
			yield return BuffAction<Charging>(Value1);
		}
	}
}
