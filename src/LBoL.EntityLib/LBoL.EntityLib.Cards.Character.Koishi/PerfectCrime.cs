using System;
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
		EnemyUnit target = selector.SelectedEnemy;
		foreach (BattleAction item in Steal(typeof(Spirit)))
		{
			yield return item;
		}
		foreach (BattleAction item2 in Steal(typeof(Graze)))
		{
			yield return item2;
		}
		foreach (BattleAction item3 in Steal(typeof(GuangxueMicai)))
		{
			yield return item3;
		}
		foreach (BattleAction item4 in Steal(typeof(Invincible)))
		{
			yield return item4;
		}
		StatusEffect statusEffect = target.GetStatusEffect(typeof(InvincibleEternal));
		if (statusEffect != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect);
			yield return new ApplyStatusEffectAction(typeof(InvincibleEternal), Battle.Player);
		}
		yield return AttackAction(selector);
		IEnumerable<BattleAction> Steal(Type se)
		{
			StatusEffect statusEffect2 = target.GetStatusEffect(se);
			if (statusEffect2 != null)
			{
				int level = statusEffect2.Level;
				yield return new RemoveStatusEffectAction(statusEffect2);
				yield return new ApplyStatusEffectAction(se, Battle.Player, level);
			}
		}
	}
}
