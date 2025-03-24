using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class SakuyaInvestigateSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarting, OnOwnerTurnStarting);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarting(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd || !Owner.IsExtraTurn)
		{
			yield break;
		}
		NotifyActivating();
		foreach (BattleAction item in DebuffAction<LockedOn>(Battle.AllAliveEnemies, Level, 0, 0, 0, startAutoDecreasing: true, 0.03f))
		{
			yield return item;
		}
	}
}
