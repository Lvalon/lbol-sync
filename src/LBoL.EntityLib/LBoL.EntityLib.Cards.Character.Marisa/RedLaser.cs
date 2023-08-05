using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class RedLaser : Card
{
	[UsedImplicitly]
	public int AttackTimes => 2;

	[UsedImplicitly]
	public DamageInfo UpgradeDamage
	{
		get
		{
			if (Config.UpgradedDamage.HasValue)
			{
				return DamageInfo.Attack(Config.UpgradedDamage.Value + AdditionalDamage + DeltaDamage, IsAccuracy);
			}
			return Damage;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (IsUpgraded)
		{
			CardGuns = new Guns(GunName, AttackTimes);
			foreach (GunPair gunPair2 in CardGuns.GunPairs)
			{
				yield return AttackAction(selector, gunPair2);
			}
			EnemyUnit selectedEnemy = selector.SelectedEnemy;
			if (selectedEnemy.IsAlive)
			{
				yield return DebuffAction<Vulnerable>(selectedEnemy, 0, Value1);
			}
		}
		else if (Overdrive(Value2))
		{
			yield return OverdriveAction(Value2);
			CardGuns = new Guns(GunName, AttackTimes);
			foreach (GunPair gunPair3 in CardGuns.GunPairs)
			{
				RedLaser redLaser = this;
				GunPair gunPair = gunPair3;
				yield return redLaser.AttackAction(selector, UpgradeDamage, gunPair);
			}
			EnemyUnit selectedEnemy2 = selector.SelectedEnemy;
			if (selectedEnemy2.IsAlive)
			{
				yield return DebuffAction<Vulnerable>(selectedEnemy2, 0, Value1);
			}
		}
		else
		{
			CardGuns = new Guns(GunName);
			yield return AttackAction(selector);
		}
	}
}
