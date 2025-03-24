using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PerfectCrime : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit enemy = selector.SelectedEnemy;
		if (enemy.Shield > 0)
		{
			int shield = enemy.Shield;
			yield return new LoseBlockShieldAction(enemy, 0, shield);
			yield return DefenseAction(0, shield, BlockShieldType.Direct, cast: false);
		}
		foreach (BattleAction item in StealActions<Graze>())
		{
			yield return item;
		}
		foreach (BattleAction item2 in StealActions<GuangxueMicai>())
		{
			yield return item2;
		}
		foreach (BattleAction item3 in StealActions<Invincible>())
		{
			yield return item3;
		}
		foreach (BattleAction item4 in StealActions<InvincibleEternal>())
		{
			yield return item4;
		}
		foreach (BattleAction item5 in StealActions<Firepower>(Value1))
		{
			yield return item5;
		}
		foreach (BattleAction item6 in StealActions<TempFirepower>(Value1))
		{
			yield return item6;
		}
		foreach (BattleAction item7 in StealActions<Spirit>(Value1))
		{
			yield return item7;
		}
		foreach (BattleAction item8 in StealActions<TempSpirit>(Value1))
		{
			yield return item8;
		}
		IEnumerable<BattleAction> StealActions<T>(int maxLevel = 0) where T : StatusEffect
		{
			if (!Battle.BattleShouldEnd && enemy.IsAlive)
			{
				T se = enemy.GetStatusEffect<T>();
				if (se != null)
				{
					if (maxLevel <= 0)
					{
						yield return new RemoveStatusEffectAction(se);
						if (se.HasLevel)
						{
							yield return BuffAction<T>(se.Level);
						}
						else if (se.HasDuration)
						{
							yield return BuffAction<T>(0, se.Duration);
						}
						else
						{
							yield return BuffAction<T>();
						}
					}
					else
					{
						int level;
						if (se.Level > Value1)
						{
							level = Value1;
							int level2 = se.Level - level;
							se.Level = level2;
							se.NotifyActivating();
						}
						else
						{
							level = se.Level;
							yield return new RemoveStatusEffectAction(se);
						}
						yield return BuffAction<T>(level);
					}
				}
			}
		}
	}
}
