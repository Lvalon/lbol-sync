using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Others;

public sealed class Poison : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		if (unit is EnemyUnit)
		{
			ReactOwnerEvent(Battle.AllEnemyTurnStarted, OnAllEnemyTurnStarted);
			ReactOwnerEvent(Owner.TurnStarted, OnEnemyTurnStarted);
		}
		else
		{
			ReactOwnerEvent(Owner.TurnStarted, OnPlayerTurnStarted);
		}
		Highlight = Level >= Owner.Hp;
		HandleOwnerEvent(Owner.HealingReceived, (HealEventArgs _) =>
		{
			Highlight = Level >= Owner.Hp;
		});
		HandleOwnerEvent(Owner.DamageReceived, (DamageEventArgs _) =>
		{
			Highlight = Level >= Owner.Hp;
		});
	}

	public override bool Stack(StatusEffect other)
	{
		Highlight = Level >= Owner.Hp;
		return base.Stack(other);
	}

	private IEnumerable<BattleAction> OnAllEnemyTurnStarted(GameEventArgs args)
	{
		return TakeEffect();
	}

	private IEnumerable<BattleAction> OnEnemyTurnStarted(UnitEventArgs args)
	{
		Unit owner = Owner;
		if (owner == null || !owner.IsExtraTurn)
		{
			yield break;
		}
		foreach (BattleAction item in TakeEffect())
		{
			yield return item;
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		return TakeEffect();
	}

	public IEnumerable<BattleAction> TakeEffect()
	{
		if (Owner != null && !Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return DamageAction.LoseLife(Owner, Level, "Poison");
			int level = Level - 1;
			Level = level;
			if (Level == 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
