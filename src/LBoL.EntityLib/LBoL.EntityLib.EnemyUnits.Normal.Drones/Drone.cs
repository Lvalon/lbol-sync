using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Adventure;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Drones;

public abstract class Drone : EnemyUnit
{
	protected override void OnEnterBattle(BattleController battle)
	{
		EnterBattle();
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(DamageReceived, OnDamageReceived);
	}

	protected virtual void EnterBattle()
	{
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<Amulet>(this, 1);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<Amulet>(this, 1));
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs arg)
	{
		if (arg.Cause == ActionCause.Card && arg.ActionSource is EmpCard)
		{
			Drone target = this;
			int? duration = 2;
			yield return new ApplyStatusEffectAction<Emi>(target, null, duration);
			Stun();
		}
	}

	protected virtual void Stun()
	{
	}
}
