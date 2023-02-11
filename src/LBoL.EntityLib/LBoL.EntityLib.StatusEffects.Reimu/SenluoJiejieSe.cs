using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class SenluoJiejieSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnTurnStarted);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs args)
	{
		if (Owner.Shield > 0)
		{
			NotifyActivating();
			int shield = Owner.Shield;
			yield return new LoseBlockShieldAction(Owner, 0, shield);
			yield return new DamageAction(Owner, Battle.EnemyGroup.Alives, DamageInfo.Reaction(shield), "森罗");
		}
		yield return new RemoveStatusEffectAction(this);
	}
}
