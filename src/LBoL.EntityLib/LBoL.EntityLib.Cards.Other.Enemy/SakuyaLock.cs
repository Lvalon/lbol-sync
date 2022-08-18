using System;
using System.Linq;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Opponent;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.Cards.Other.Enemy;

public sealed class SakuyaLock : Card
{
	protected override int AdditionalValue1
	{
		get
		{
			EnemyUnit enemyUnit = Battle?.EnemyGroup.FirstOrDefault((EnemyUnit u) => u is Sakuya);
			StatusEffect statusEffect = enemyUnit?.StatusEffects.FirstOrDefault((StatusEffect se) => se is PrivateSquare);
			if (statusEffect == null)
			{
				return 0;
			}
			int val = statusEffect.Level + enemyUnit.TotalFirepower;
			return Math.Max(0, val);
		}
	}
}
