using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

public sealed class TimeAuraSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd || Battle.EnemyGroup.Alives == null)
		{
			yield break;
		}
		NotifyActivating();
		int aliveCount = Battle.EnemyGroup.Alives.Count();
		yield return PerformAction.Sfx("SakuyaSpellMain");
		yield return PerformAction.Effect(Battle.Player, "TimePulse", 0.5f, "SakuyaSpellMain");
		foreach (EnemyUnit alife in Battle.EnemyGroup.Alives)
		{
			yield return PerformAction.Effect(alife, "TimePulseHit");
		}
		yield return new DamageAction(Owner, Battle.EnemyGroup.Alives, DamageInfo.Reaction(Level), "Instant.4");
		if (aliveCount < Level)
		{
			Level -= aliveCount;
		}
		else
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
