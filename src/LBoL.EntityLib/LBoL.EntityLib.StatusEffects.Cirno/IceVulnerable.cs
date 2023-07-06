using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class IceVulnerable : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.DamageReceiving, OnDamageReceiving);
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		args.DamageInfo = args.DamageInfo.MultiplyBy(2);
		args.AddModifier(this);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
