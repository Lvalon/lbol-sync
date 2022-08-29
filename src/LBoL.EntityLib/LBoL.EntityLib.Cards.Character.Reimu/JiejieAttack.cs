using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class JiejieAttack : Card
{
	private string Gun1
	{
		get
		{
			if (!IsUpgraded)
			{
				return "结界猛击";
			}
			return "结界猛击B";
		}
	}

	private string Gun2
	{
		get
		{
			if (!IsUpgraded)
			{
				return "结界猛击2";
			}
			return "结界猛击2B";
		}
	}

	[UsedImplicitly]
	public DamageInfo ShieldDamage => DamageInfo.Attack(Battle.Player.Shield, IsAccuracy);

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit enemy = selector.SelectedEnemy;
		yield return AttackAction(enemy, Damage, Gun1);
		if (enemy.IsAlive && Battle.Player.Shield > 0)
		{
			yield return AttackAction(enemy, ShieldDamage, Gun2);
		}
	}
}
