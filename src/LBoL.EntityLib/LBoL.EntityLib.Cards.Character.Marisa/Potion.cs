using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Marisa;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Marisa;

public sealed class Potion : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		return EnterHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (dstZone != CardZone.Hand)
		{
			return null;
		}
		return EnterHandReactor();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand)
		{
			React(EnterHandReactor());
		}
	}

	private IEnumerable<BattleAction> EnterHandReactor()
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (Zone != CardZone.Hand)
		{
			Debug.LogWarning(Name + " is not in hand.");
			yield break;
		}
		yield return new GainManaAction(Mana);
		EnemyUnit enemyUnit = Battle.EnemyGroup.Where((EnemyUnit u) => u.IsAlive).Sample(GameRun.BattleRng);
		if (enemyUnit != null && enemyUnit.IsAlive)
		{
			yield return AttackAction(enemyUnit);
		}
		yield return new ExileCardAction(this);
		ChargingPotionSe statusEffect = Battle.Player.GetStatusEffect<ChargingPotionSe>();
		if (statusEffect != null)
		{
			statusEffect.NotifyActivating();
			yield return BuffAction<Charging>(statusEffect.Level);
		}
		PotionDefenseSe statusEffect2 = Battle.Player.GetStatusEffect<PotionDefenseSe>();
		if (statusEffect2 != null)
		{
			statusEffect2.NotifyActivating();
			yield return DefenseAction(0, statusEffect2.Level, BlockShieldType.Direct, cast: false);
		}
	}
}
