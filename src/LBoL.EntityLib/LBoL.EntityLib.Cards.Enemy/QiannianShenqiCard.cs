using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

namespace LBoL.EntityLib.Cards.Enemy;

[UsedImplicitly]
public sealed class QiannianShenqiCard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit enemyUnit = Battle.EnemyGroup.FirstOrDefault((EnemyUnit u) => u is Seija && u.IsAlive);
		if (enemyUnit == null)
		{
			yield break;
		}
		StatusEffect statusEffect = enemyUnit.StatusEffects.FirstOrDefault((StatusEffect se) => se is QiannianShenqiSe);
		if (statusEffect != null)
		{
			if (statusEffect.Level != Value1)
			{
				statusEffect.Level = Value1;
			}
			((QiannianShenqiSe)statusEffect).LoseLifeVersion = true;
		}
	}
}
