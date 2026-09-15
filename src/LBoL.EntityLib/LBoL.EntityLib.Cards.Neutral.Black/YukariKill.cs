using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class YukariKill : DisposableCard
{
	protected override IEnumerable<BattleAction> PlayCardPerformAction()
	{
		yield break;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit enemy = selector.SelectedEnemy;
		EnemyType type = enemy.Config.Type;
		if ((type == EnemyType.Boss || type == EnemyType.Elite) && !(enemy is LightFairy))
		{
			yield return new DamageAction(Battle.Player, enemy, DamageInfo.Reaction(Value1), "YukariKill");
			yield break;
		}
		yield return PerformAction.Animation(Battle.Player, "shoot2");
		yield return PerformAction.Gun(Battle.Player, enemy, "YukariKill");
		yield return new ForceKillAction(Battle.Player, enemy);
	}
}
