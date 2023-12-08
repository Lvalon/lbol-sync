using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class BossAct : StatusEffect
{
	private int CriticalLife { get; set; }

	protected override void OnAdded(Unit unit)
	{
		CriticalLife = Owner.MaxHp / 4;
		Count = CriticalLife;
		HandleOwnerEvent(unit.DamageTaking, OnDamageTaking);
		HandleOwnerEvent(unit.DamageReceived, OnDamageReceived);
		ReactOwnerEvent(unit.StatisticalTotalDamageReceived, OnStatisticalTotalDamageReceived);
	}

	private void OnDamageTaking(DamageEventArgs args)
	{
		int num = args.DamageInfo.Damage.RoundToInt() - Count - Owner.Shield - Owner.Block;
		if (num > 0)
		{
			args.DamageInfo = args.DamageInfo.ReduceActualDamageBy(num);
			NotifyActivating();
			args.AddModifier(this);
		}
	}

	private void OnDamageReceived(DamageEventArgs args)
	{
		Count -= args.DamageInfo.Damage.RoundToInt();
	}

	private IEnumerable<BattleAction> OnStatisticalTotalDamageReceived(StatisticalDamageEventArgs args)
	{
		if (Count == 0)
		{
			Unit owner = Owner;
			if (owner is EnemyUnit enemy)
			{
				yield return PerformAction.Wait(1f);
				int turnCounter = enemy.TurnCounter + 1;
				enemy.TurnCounter = turnCounter;
				yield return new EnemyTurnAction(enemy);
				enemy.UpdateTurnMoves();
			}
			Count = CriticalLife;
		}
	}
}
