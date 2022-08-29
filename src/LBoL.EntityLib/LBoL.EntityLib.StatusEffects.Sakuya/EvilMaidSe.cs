using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class EvilMaidSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarting, OnOwnerTurnStarting);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarting(UnitEventArgs args)
	{
		NotifyActivating();
		PlayerUnit player = Battle.Player;
		int? duration = Level;
		yield return new ApplyStatusEffectAction<EvilMaidDoubleAttack>(player, null, duration);
		yield return new RemoveStatusEffectAction(this);
	}
}
