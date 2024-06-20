using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaAttackX : Card
{
	private const string UpGun = "推进之银up";

	private const string DownGun = "推进之银down";

	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return pooledMana;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int num = SynergyAmount(consumingMana, ManaColor.Any);
		EnemyUnit target = selector.SelectedEnemy;
		if (num <= 0)
		{
			yield break;
		}
		bool flag = Random.Range(0f, 1f) > 0.5f;
		Guns guns = new Guns(flag ? "推进之银up" : "推进之银down");
		for (int i = 1; i < num; i++)
		{
			Guns guns2 = guns;
			string gunName;
			if (flag)
			{
				gunName = ((i % 2 == 0) ? "推进之银up" : "推进之银down");
			}
			else
			{
				gunName = ((i % 2 == 1) ? "推进之银up" : "推进之银down");
			}
			guns2.Add(gunName);
		}
		foreach (GunPair gunPair in guns.GunPairs)
		{
			if (!target.IsAlive)
			{
				if (Battle.BattleShouldEnd)
				{
					yield return new EndShootAction(Battle.Player);
					yield break;
				}
				target = Battle.AllAliveEnemies.Sample(GameRun.BattleRng);
			}
			yield return new DamageAction(Battle.Player, target, Damage, gunPair.GunName, gunPair.GunType);
		}
	}
}
